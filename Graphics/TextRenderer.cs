using OpenTK.Mathematics;

namespace SpongeBobBurgerCatcher.Graphics
{
    /// <summary>
    /// Vector (stroke) font. Each glyph is a few polylines on a 4 x 6 grid
    /// (x = 0..4, y = 0..6, y up). A glyph string is written as "xy xy xy|xy xy":
    /// every two digits are one point, spaces connect points, '|' starts a new stroke.
    /// All segments of one string are sent in ONE draw call to Shapes.DrawLineSegments
    /// (Bresenham pixels drawn as GL_POINTS). No fonts, no textures, no libraries.
    /// size = world units per grid cell, so text height = 6 * size.
    /// </summary>
    public sealed class TextRenderer
    {
        private const float GlyphWidth = 4f;
        private const float Advance = 6f;

        private static readonly Dictionary<char, Vector2[]> Glyphs = Build();
        private readonly List<Vector2> _segments = new();

        private static Dictionary<char, Vector2[]> Build()
        {
            var defs = new Dictionary<char, string>
            {
                ['A'] = "00 26 40|12 32",
                ['B'] = "00 06 36 45 44 33 03|33 42 41 30 00",
                ['C'] = "41 30 10 01 05 16 36 45",
                ['D'] = "00 06 36 45 41 30 00",
                ['E'] = "46 06 00 40|03 33",
                ['F'] = "46 06 00|03 33",
                ['G'] = "45 36 16 05 01 10 30 41 43 23",
                ['H'] = "06 00|46 40|03 43",
                ['I'] = "06 46|26 20|00 40",
                ['J'] = "46 41 30 10 01",
                ['K'] = "06 00|46 03 40",
                ['L'] = "06 00 40",
                ['M'] = "00 06 23 46 40",
                ['N'] = "00 06 40 46",
                ['O'] = "10 01 05 16 36 45 41 30 10",
                ['P'] = "00 06 36 45 44 33 03",
                ['Q'] = "10 01 05 16 36 45 41 30 10|22 40",
                ['R'] = "00 06 36 45 44 33 03|23 40",
                ['S'] = "45 36 16 05 04 13 33 42 41 30 10 01",
                ['T'] = "06 46|26 20",
                ['U'] = "06 01 10 30 41 46",
                ['V'] = "06 20 46",
                ['W'] = "06 10 23 30 46",
                ['X'] = "00 46|06 40",
                ['Y'] = "06 23 46|23 20",
                ['Z'] = "06 46 00 40",
                ['0'] = "10 01 05 16 36 45 41 30 10|14 32",
                ['1'] = "13 26 20|00 40",
                ['2'] = "05 16 36 45 44 00 40",
                ['3'] = "05 16 36 45 44 33 13|33 42 41 30 10 01",
                ['4'] = "36 02 42|36 30",
                ['5'] = "46 06 03 33 42 41 30 10 01",
                ['6'] = "45 36 16 05 01 10 30 41 42 33 03",
                ['7'] = "06 46 20",
                ['8'] = "13 02 01 10 30 41 42 33 13 04 05 16 36 45 44 33",
                ['9'] = "01 10 30 41 45 36 16 05 04 13 43",
                [':'] = "21 22|24 25",
                ['+'] = "13 33|22 24",
                ['-'] = "13 33",
                ['.'] = "00 01",
                ['!'] = "26 22|20 21",
                ['/'] = "00 46",
                ['='] = "12 32|14 34",
                [','] = "20 11",
            };

            var result = new Dictionary<char, Vector2[]>();
            foreach (var kv in defs)
            {
                var list = new List<Vector2>();
                foreach (string stroke in kv.Value.Split('|'))
                {
                    string[] pts = stroke.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i + 1 < pts.Length; i++)       // consecutive points -> segments
                    {
                        list.Add(new Vector2(pts[i][0] - '0', pts[i][1] - '0'));
                        list.Add(new Vector2(pts[i + 1][0] - '0', pts[i + 1][1] - '0'));
                    }
                }
                result[kv.Key] = list.ToArray();
            }
            return result;
        }

        /// <summary>Width of a text in world units.</summary>
        public static float Measure(string text, float size)
            => text.Length == 0 ? 0f : ((text.Length - 1) * Advance + GlyphWidth) * size;

        /// <summary>Draws text with its bottom-left corner at (x, y). Optional drop shadow.</summary>
        public void Draw(Shapes s, string text, float x, float y, float size, Color4 color, Color4? shadow = null)
        {
            if (shadow.HasValue) Pass(s, text, x + size * 0.5f, y - size * 0.5f, size, shadow.Value);
            Pass(s, text, x, y, size, color);
        }

        public void DrawCentered(Shapes s, string text, float centerX, float y, float size,
                                 Color4 color, Color4? shadow = null)
            => Draw(s, text, centerX - Measure(text, size) / 2f, y, size, color, shadow);

        private void Pass(Shapes s, string text, float x, float y, float size, Color4 color)
        {
            _segments.Clear();
            float cx = x;
            foreach (char ch in text)
            {
                if (Glyphs.TryGetValue(char.ToUpperInvariant(ch), out var seg))
                    foreach (var p in seg)
                        _segments.Add(new Vector2(cx + p.X * size, y + p.Y * size));
                cx += Advance * size;
            }
            s.Model = Matrix4.Identity;
            s.DrawLineSegments(_segments, color, MathF.Max(1.5f, size * 0.9f));
        }
    }
}