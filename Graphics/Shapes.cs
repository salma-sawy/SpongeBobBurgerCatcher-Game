using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace SpongeBobBurgerCatcher.Graphics
{
    public enum LineAlgorithm { Bresenham, DDA }

    /// <summary>
    /// Reusable drawing functions: DrawLine, DrawCircle, DrawEllipse (+ helpers).
    /// The point generation uses the algorithms from the university labs
    /// (DDA, Bresenham, Midpoint Circle, Midpoint Ellipse). Only the OUTPUT
    /// step changed: instead of SetPixel / FillRectangle the points are written
    /// into a vertex array (x, y, r, g, b, a) and sent to the Renderer.
    ///
    /// Shapes draw in LOCAL coordinates; set <see cref="Model"/> first to
    /// move / rotate / scale / reflect / shear the result (vertex shader).
    ///
    /// PRIMITIVES USED:
    ///   Points         -> lines (algorithm pixels), DrawCirclePoints, DrawPoint
    ///   LineLoop       -> DrawCircleOutline, DrawEllipseOutline, DrawLineLoop
    ///   LineStrip      -> DrawLineStrip
    ///   TriangleFan    -> DrawCircle / DrawEllipse (filled)
    ///   TriangleStrip  -> DrawRect / DrawRectGradient
    ///   Triangles      -> DrawTriangle
    /// </summary>
    public sealed class Shapes
    {
        private readonly Renderer _renderer;

        // Reusable vertex array (no per-frame allocation once warmed up)
        private float[] _data = new float[6 * 2048];
        private int _count;

        private readonly List<Vector2> _linePoints = new();
        private readonly Dictionary<int, Vector2[]> _circleCache = new();
        private readonly Dictionary<(int, int), Vector2[]> _ellipseCache = new();

        /// <summary>Transformation matrix applied (in the vertex shader) to everything drawn next.</summary>
        public Matrix4 Model { get; set; } = Matrix4.Identity;

        /// <summary>Algorithm used by the simple DrawLine overload.</summary>
        public LineAlgorithm LineMode { get; set; } = LineAlgorithm.Bresenham;

        public Shapes(Renderer renderer) => _renderer = renderer;

        // ------------------------------------------------------------------
        //  LINES  (GL_POINTS produced by DDA or Bresenham)
        // ------------------------------------------------------------------

        public void DrawLine(Vector2 start, Vector2 end, Color4 color, float thickness = 3f)
            => DrawLine(start, end, color, color, thickness, LineMode);

        /// <summary>Line with a color per end: vertex colors blend along the line.</summary>
        public void DrawLine(Vector2 start, Vector2 end, Color4 colorStart, Color4 colorEnd,
                             float thickness, LineAlgorithm algorithm)
        {
            _linePoints.Clear();
            if (algorithm == LineAlgorithm.DDA)
                LineDDA(start.X, start.Y, end.X, end.Y, _linePoints);
            else
                LineBresenham((int)MathF.Round(start.X), (int)MathF.Round(start.Y),
                              (int)MathF.Round(end.X), (int)MathF.Round(end.Y), _linePoints);

            int n = _linePoints.Count;
            for (int i = 0; i < n; i++)
            {
                float t = n > 1 ? i / (float)(n - 1) : 0f;
                Add(_linePoints[i].X, _linePoints[i].Y, Lerp(colorStart, colorEnd, t));
            }
            Flush(PrimitiveType.Points, thickness);
        }

                /// <summary>
        /// Many line segments in ONE draw call (used by the text renderer).
        /// endpoints = p0, p1, p2, p3, ... where each PAIR is one segment.
        /// Uses the lab's Bresenham algorithm; the pixels are drawn as GL_POINTS.
        /// </summary>
        public void DrawLineSegments(IList<Vector2> endpoints, Color4 color, float thickness = 3f)
        {
            for (int i = 0; i + 1 < endpoints.Count; i += 2)
            {
                _linePoints.Clear();
                LineBresenham((int)MathF.Round(endpoints[i].X), (int)MathF.Round(endpoints[i].Y),
                              (int)MathF.Round(endpoints[i + 1].X), (int)MathF.Round(endpoints[i + 1].Y),
                              _linePoints);
                foreach (var p in _linePoints) Add(p.X, p.Y, color);
            }
            Flush(PrimitiveType.Points, thickness);
        }

        // ------------------------------------------------------------------
        //  CIRCLES  (Midpoint Circle)
        // ------------------------------------------------------------------

        /// <summary>Filled circle (TriangleFan), one color.</summary>
        public void DrawCircle(Vector2 center, float radius, Color4 color)
            => DrawCircleGradient(center, radius, color, color);

        /// <summary>Filled circle whose color blends from center to edge (vertex colors).</summary>
        public void DrawCircleGradient(Vector2 center, float radius, Color4 centerColor, Color4 edgeColor)
        {
            Vector2[] ring = GetCirclePerimeter(ToRadius(radius));
            Add(center.X, center.Y, centerColor);                       // fan hub
            foreach (var p in ring) Add(center.X + p.X, center.Y + p.Y, edgeColor);
            Add(center.X + ring[0].X, center.Y + ring[0].Y, edgeColor); // close the fan
            Flush(PrimitiveType.TriangleFan);
        }

        /// <summary>Circle outline (LineLoop).</summary>
        public void DrawCircleOutline(Vector2 center, float radius, Color4 color)
        {
            foreach (var p in GetCirclePerimeter(ToRadius(radius)))
                Add(center.X + p.X, center.Y + p.Y, color);
            Flush(PrimitiveType.LineLoop);
        }

        /// <summary>The raw pixels of the midpoint algorithm, drawn as GL_POINTS.</summary>
        public void DrawCirclePoints(Vector2 center, float radius, Color4 color, float pointSize = 3f)
        {
            foreach (var p in GetCirclePerimeter(ToRadius(radius)))
                Add(center.X + p.X, center.Y + p.Y, color);
            Flush(PrimitiveType.Points, pointSize);
        }

        // ------------------------------------------------------------------
        //  ELLIPSES  (Midpoint Ellipse)
        // ------------------------------------------------------------------

        public void DrawEllipse(Vector2 center, float radiusX, float radiusY, Color4 color)
            => DrawEllipseGradient(center, radiusX, radiusY, color, color);

        public void DrawEllipseGradient(Vector2 center, float radiusX, float radiusY,
                                        Color4 centerColor, Color4 edgeColor)
        {
            Vector2[] ring = GetEllipsePerimeter(ToRadius(radiusX), ToRadius(radiusY));
            Add(center.X, center.Y, centerColor);
            foreach (var p in ring) Add(center.X + p.X, center.Y + p.Y, edgeColor);
            Add(center.X + ring[0].X, center.Y + ring[0].Y, edgeColor);
            Flush(PrimitiveType.TriangleFan);
        }

        public void DrawEllipseOutline(Vector2 center, float radiusX, float radiusY, Color4 color)
        {
            foreach (var p in GetEllipsePerimeter(ToRadius(radiusX), ToRadius(radiusY)))
                Add(center.X + p.X, center.Y + p.Y, color);
            Flush(PrimitiveType.LineLoop);
        }

        // ------------------------------------------------------------------
        //  OTHER PRIMITIVES
        // ------------------------------------------------------------------

        public void DrawPoint(Vector2 position, Color4 color, float size)
        {
            Add(position.X, position.Y, color);
            Flush(PrimitiveType.Points, size);
        }

        /// <summary>Rectangle (x,y = bottom-left) as a TriangleStrip.</summary>
        public void DrawRect(float x, float y, float w, float h, Color4 color)
            => DrawRectGradient(x, y, w, h, color, color);

        /// <summary>Rectangle with a bottom color and a top color (vertex colors interpolate).</summary>
        public void DrawRectGradient(float x, float y, float w, float h, Color4 bottom, Color4 top)
        {
            Add(x,     y,     bottom);
            Add(x + w, y,     bottom);
            Add(x,     y + h, top);
            Add(x + w, y + h, top);
            Flush(PrimitiveType.TriangleStrip);
        }

        public void DrawTriangle(Vector2 a, Vector2 b, Vector2 c, Color4 color)
            => DrawTriangle(a, b, c, color, color, color);

        /// <summary>Triangle with one color per vertex (smooth blend inside).</summary>
        public void DrawTriangle(Vector2 a, Vector2 b, Vector2 c, Color4 ca, Color4 cb, Color4 cc)
        {
            Add(a.X, a.Y, ca);
            Add(b.X, b.Y, cb);
            Add(c.X, c.Y, cc);
            Flush(PrimitiveType.Triangles);
        }

        /// <summary>
        /// Star / sparkle (TriangleFan). Alternates outer and inner radius.
        /// points = 4 gives a sparkle, 5 a starfish or star.
        /// </summary>
        public void DrawStar(Vector2 center, float outerRadius, float innerRadius,
                             Color4 color, int points = 4, float rotation = 0f)
        {
            Add(center.X, center.Y, color);                       // fan hub
            int n = points * 2;
            for (int i = 0; i <= n; i++)                          // i = n closes the fan
            {
                float r = (i % 2 == 0) ? outerRadius : innerRadius;
                float a = rotation + MathF.PI / 2f + MathF.PI * 2f * i / n;
                Add(center.X + r * MathF.Cos(a), center.Y + r * MathF.Sin(a), color);
            }
            Flush(PrimitiveType.TriangleFan);
        }

        /// <summary>Open polyline through the given points (LineStrip).</summary>
        public void DrawLineStrip(Vector2[] points, Color4 color)
        {
            foreach (var p in points) Add(p.X, p.Y, color);
            Flush(PrimitiveType.LineStrip);
        }

        /// <summary>Closed polyline (LineLoop).</summary>
        public void DrawLineLoop(Vector2[] points, Color4 color)
        {
            foreach (var p in points) Add(p.X, p.Y, color);
            Flush(PrimitiveType.LineLoop);
        }

        // ==================================================================
        //  LAB ALGORITHMS (logic preserved; output = list of points)
        // ==================================================================

        /// <summary>LAB: DDA line. Same formulas as DDA_Lab_2; points go to a list.</summary>
        private static void LineDDA(float x1, float y1, float x2, float y2, List<Vector2> output)
        {
            float DX = x2 - x1;
            float DY = y2 - y1;
            float step = Math.Max(Math.Abs(DX), Math.Abs(DY));
            if (step == 0) step = 1;                 // protection from division by zero

            float Xinc = DX / step;
            float Yinc = DY / step;

            float X = x1;
            float Y = y1;
            for (int initial = 0; initial <= step; initial++)
            {
                int p_x = (int)Math.Round(X);
                int p_y = (int)Math.Round(Y);
                output.Add(new Vector2(p_x, p_y));   // lab: FillRectangle at (p_x, p_y)

                X += Xinc;
                Y += Yinc;
            }
        }

        /// <summary>LAB: Bresenham line (all directions). Same logic as the Bresenham lab.</summary>
        private static void LineBresenham(int x1, int y1, int x2, int y2, List<Vector2> output)
        {
            int dx = Math.Abs(x2 - x1);
            int dy = Math.Abs(y2 - y1);
            int sx = Math.Sign(x2 - x1);
            int sy = Math.Sign(y2 - y1);

            bool steep = dy > dx;
            int major = steep ? dy : dx;
            int minor = steep ? dx : dy;

            int p = 2 * minor - major;
            int x = x1, y = y1;

            for (int k = 0; k <= major; k++)
            {
                output.Add(new Vector2(x, y));       // lab: pts.Add(new Point(x, y))

                if (p < 0)
                {
                    p += 2 * minor;
                }
                else
                {
                    p += 2 * (minor - major);
                    if (steep) x += sx; else y += sy;
                }

                if (steep) y += sy; else x += sx;
            }
        }

        /// <summary>
        /// LAB: Midpoint circle. The loop is the lab loop; the lab plotted 8 symmetric
        /// pixels per step. Here the first octant is stored and the other 7 are
        /// mirrored AFTERWARDS, in angular order, so the ring can be used by
        /// TriangleFan / LineLoop (counter-clockwise, starting at angle 0).
        /// </summary>
        private Vector2[] GetCirclePerimeter(int r)
        {
            if (_circleCache.TryGetValue(r, out var cached)) return cached;

            var oct = new List<(int x, int y)>();
            int x = 0, y = r;           // step 1
            int p = 1 - r;              // step 2
            while (x <= y)              // step 6
            {
                oct.Add((x, y));        // lab: 8 x Plot(...) -> store one, mirror later

                x++;                    // step 3
                if (p < 0)
                {
                    p += 2 * x + 1;
                }
                else
                {
                    y--;
                    p += 2 * x + 1 - 2 * y;
                }
            }

            int n = oct.Count;
            var ring = new Vector2[8 * n];
            int i = 0;
            for (int k = 0; k < n; k++)      ring[i++] = new Vector2( oct[k].y,  oct[k].x);   //   0..45
            for (int k = n - 1; k >= 0; k--) ring[i++] = new Vector2( oct[k].x,  oct[k].y);   //  45..90
            for (int k = 0; k < n; k++)      ring[i++] = new Vector2(-oct[k].x,  oct[k].y);   //  90..135
            for (int k = n - 1; k >= 0; k--) ring[i++] = new Vector2(-oct[k].y,  oct[k].x);   // 135..180
            for (int k = 0; k < n; k++)      ring[i++] = new Vector2(-oct[k].y, -oct[k].x);   // 180..225
            for (int k = n - 1; k >= 0; k--) ring[i++] = new Vector2(-oct[k].x, -oct[k].y);   // 225..270
            for (int k = 0; k < n; k++)      ring[i++] = new Vector2( oct[k].x, -oct[k].y);   // 270..315
            for (int k = n - 1; k >= 0; k--) ring[i++] = new Vector2( oct[k].y, -oct[k].x);   // 315..360

            _circleCache[r] = ring;
            return ring;
        }

        /// <summary>
        /// LAB: Midpoint ellipse (Region 1 + Region 2, a = Rx, b = Ry). The lab computed
        /// the first quadrant and plotted 4 symmetric points; here the quadrant is stored
        /// and mirrored in angular order afterwards.
        /// </summary>
        private Vector2[] GetEllipsePerimeter(int a, int b)
        {
            if (_ellipseCache.TryGetValue((a, b), out var cached)) return cached;

            var quad = new List<(int x, int y)>();
            double a2 = (double)a * a;
            double b2 = (double)b * b;

            int x = 0;
            int y = b;
            double dx = 0;
            double dy = 2 * a2 * y;

            // ---- Region 1: slope magnitude < 1 ----
            double p = b2 - (a2 * b) + (a2 / 4.0);
            while (dx < dy)
            {
                quad.Add((x, y));               // lab: PlotAndLog(...)

                x++;
                dx += 2 * b2;
                if (p < 0)
                {
                    p += dx + b2;
                }
                else
                {
                    y--;
                    dy -= 2 * a2;
                    p += dx - dy + b2;
                }
            }

            // ---- Region 2: slope magnitude >= 1 ----
            double q = b2 * Math.Pow(x + 0.5, 2) +
                       a2 * Math.Pow(y - 1, 2) -
                       a2 * b2;
            while (y >= 0)
            {
                quad.Add((x, y));               // lab: PlotAndLog(...)

                y--;
                dy -= 2 * a2;
                if (q > 0)
                {
                    q += a2 - dy;
                }
                else
                {
                    x++;
                    dx += 2 * b2;
                    q += dx - dy + a2;
                }
            }

            // quad runs from (0,b) at 90 degrees to (a,0) at 0 degrees
            int n = quad.Count;
            var ring = new Vector2[4 * n];
            int i = 0;
            for (int k = n - 1; k >= 0; k--) ring[i++] = new Vector2( quad[k].x,  quad[k].y);   //   0..90
            for (int k = 0; k < n; k++)      ring[i++] = new Vector2(-quad[k].x,  quad[k].y);   //  90..180
            for (int k = n - 1; k >= 0; k--) ring[i++] = new Vector2(-quad[k].x, -quad[k].y);   // 180..270
            for (int k = 0; k < n; k++)      ring[i++] = new Vector2( quad[k].x, -quad[k].y);   // 270..360

            _ellipseCache[(a, b)] = ring;
            return ring;
        }

        // ==================================================================
        //  Vertex array helpers
        // ==================================================================

        private static int ToRadius(float r) => Math.Max(1, (int)MathF.Round(r));

        private static Color4 Lerp(Color4 a, Color4 b, float t)
            => new Color4(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t,
                          a.B + (b.B - a.B) * t, a.A + (b.A - a.A) * t);

        /// <summary>Appends one vertex: position + color (the VERTEX COLOR requirement).</summary>
        private void Add(float x, float y, Color4 c)
        {
            if ((_count + 1) * 6 > _data.Length) Array.Resize(ref _data, _data.Length * 2);
            int i = _count * 6;
            _data[i] = x;     _data[i + 1] = y;
            _data[i + 2] = c.R; _data[i + 3] = c.G; _data[i + 4] = c.B; _data[i + 5] = c.A;
            _count++;
        }

        /// <summary>One draw call with the current Model matrix, then reset the buffer.</summary>
        private void Flush(PrimitiveType primitive, float pointSize = 1f)
        {
            _renderer.Draw(primitive, _data, _count, Model, pointSize);
            _count = 0;
        }
    }
}