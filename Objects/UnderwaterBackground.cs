using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Core;
using SpongeBobBurgerCatcher.Graphics;
using static SpongeBobBurgerCatcher.Graphics.Col;

namespace SpongeBobBurgerCatcher.Objects
{
    /// <summary>
    /// The whole cartoon seabed, drawn from primitives (no images).
    /// Update(dt) animates bubbles, fish, seaweed and light rays.
    /// Draw(shapes) draws from back to front:
    ///   water -> light rays -> far hills -> sand -> coral/rocks/seaweed -> front dunes
    ///   -> sand speckles -> shells/starfish -> fish -> bubbles.
    /// The sides are busy and the middle stays calm so gameplay objects are easy to see.
    /// </summary>
    public sealed class UnderwaterBackground
    {
        private const float W = Game.WorldWidth;
        private const float H = Game.WorldHeight;

        private readonly Random _rng = new Random(381);   // fixed seed = same layout each run
        private readonly List<Bubble> _bubbles = new();
        private readonly List<Fish> _fish = new();
        private readonly List<Seaweed> _seaweed = new();
        private readonly Vector2[] _speckles = new Vector2[70];
        private float _time;

        // x, y, radiusX, radiusY
        private static readonly float[][] Rocks =
        {
            new[] { 35f, 112f, 60f, 38f }, new[] { 330f, 106f, 34f, 20f },
            new[] { 860f, 100f, 30f, 18f }, new[] { 1000f, 108f, 40f, 24f },
            new[] { 1215f, 115f, 64f, 42f },
        };

        public UnderwaterBackground()
        {
            for (int i = 0; i < 28; i++) _bubbles.Add(new Bubble(_rng, true));

            // x, y, speed (px/s), size, direction, body color, fin color  -> all different speeds
            _fish.Add(new Fish(100, 430, 45, 1.0f,  1, C(1f, 0.55f, 0.15f), C(0.9f, 0.25f, 0.1f)));
            _fish.Add(new Fish(900, 560, 75, 0.8f, -1, C(0.3f, 0.8f, 0.5f), C(0.1f, 0.5f, 0.3f)));
            _fish.Add(new Fish(500, 640, 28, 1.3f,  1, C(0.95f, 0.5f, 0.7f), C(0.7f, 0.2f, 0.5f)));
            _fish.Add(new Fish(300, 330, 58, 0.9f, -1, C(0.6f, 0.6f, 1f), C(0.3f, 0.3f, 0.8f)));
            _fish.Add(new Fish(1100, 480, 95, 0.7f, -1, C(1f, 0.9f, 0.3f), C(0.9f, 0.6f, 0.1f)));

            var dark = C(0.02f, 0.35f, 0.12f);
            var light = C(0.35f, 0.85f, 0.3f);
            float[] xs = { 40f, 110f, 180f, 1100f, 1170f, 1240f };
            float[] hs = { 170f, 130f, 100f, 110f, 175f, 140f };
            for (int i = 0; i < xs.Length; i++)
                _seaweed.Add(new Seaweed(xs[i], 100f, hs[i], i * 0.9f, dark, light));

            for (int i = 0; i < _speckles.Length; i++)
                _speckles[i] = new Vector2(_rng.NextSingle() * W, 5f + _rng.NextSingle() * 100f);
        }

        public void Update(float dt)
        {
            _time += dt;
            foreach (var b in _bubbles) b.Update(dt, _rng);
            foreach (var f in _fish) f.Update(dt);
            foreach (var w in _seaweed) w.Update(dt);
        }

        public void Draw(Shapes s)
        {
            s.Model = Matrix4.Identity;

            // 1) Water: vertex colors blend dark (bottom) -> light (top), plus a soft overlay
            s.DrawRectGradient(0, 0, W, H, C(0.03f, 0.28f, 0.55f), C(0.2f, 0.7f, 0.95f));
            s.DrawRectGradient(0, 360, W, 360, C(0.5f, 0.9f, 1f, 0f), C(0.5f, 0.9f, 1f, 0.18f));

            // 2) Light rays drifting slowly (TRANSLATION of a triangle with alpha vertex colors)
            for (int i = 0; i < 4; i++)
            {
                float x0 = 180f + i * 330f + 40f * MathF.Sin(_time * 0.25f + i * 1.7f);
                s.DrawTriangle(new Vector2(x0 - 40f, H), new Vector2(x0 + 40f, H), new Vector2(x0 - 160f, 110f),
                               C(1f, 1f, 0.85f, 0.16f), C(1f, 1f, 0.85f, 0.16f), C(1f, 1f, 0.85f, 0f));
            }

            // 3) Far hills
            s.DrawEllipse(new Vector2(250, 150), 300, 70, C(0.08f, 0.3f, 0.55f, 0.55f));
            s.DrawEllipse(new Vector2(900, 160), 340, 80, C(0.08f, 0.3f, 0.55f, 0.55f));
            s.DrawEllipse(new Vector2(600, 140), 260, 50, C(0.06f, 0.26f, 0.5f, 0.5f));

            // 4) Sand base
            s.DrawRectGradient(0, 0, W, 115, C(0.82f, 0.66f, 0.32f), C(0.97f, 0.86f, 0.52f));

            // 5) Coral, rocks and seaweed (their bases sit in the sand, hidden by the dunes)
            DrawTubeCoral(s, 205, 100);
            DrawBrainCoral(s, 290, 95);
            DrawBranchCoral(s, 365, 100, C(1f, 0.4f, 0.3f));
            DrawBranchCoral(s, 930, 100, C(1f, 0.55f, 0.2f));
            DrawBrainCoral(s, 1010, 95);
            DrawTubeCoral(s, 1050, 100);
            foreach (var r in Rocks) DrawRock(s, r[0], r[1], r[2], r[3]);
            foreach (var w in _seaweed) w.Draw(s);

            // 6) Front dunes (cover the bases) and sand speckles (Points)
            s.DrawEllipseGradient(new Vector2(90, 40), 240, 62, C(0.97f, 0.87f, 0.55f), C(0.88f, 0.74f, 0.4f));
            s.DrawEllipseGradient(new Vector2(1190, 40), 260, 62, C(0.97f, 0.87f, 0.55f), C(0.88f, 0.74f, 0.4f));
            foreach (var p in _speckles) s.DrawPoint(p, C(0.72f, 0.57f, 0.28f), 3f);

            // 7) Shells and starfish
            DrawScallop(s, 380, 50);
            DrawScallop(s, 780, 38);
            DrawSpiralShell(s, 560, 28);
            s.DrawStar(new Vector2(900, 45), 17, 7, C(1f, 0.5f, 0.3f), 5);

            // 8) Moving life: fish, then bubbles
            foreach (var f in _fish) f.Draw(s);
            foreach (var b in _bubbles) b.Draw(s);

            s.Model = Matrix4.Identity;
        }

        // ---------------- decoration helpers (world coordinates, Model = identity) ----------------

        private static void DrawRock(Shapes s, float x, float y, float rx, float ry)
        {
            s.DrawEllipseGradient(new Vector2(x, y), rx, ry, C(0.6f, 0.6f, 0.68f), C(0.32f, 0.33f, 0.42f));
            s.DrawEllipseOutline(new Vector2(x, y), rx, ry, C(0.2f, 0.2f, 0.3f));
            s.DrawEllipse(new Vector2(x - rx * 0.3f, y + ry * 0.35f), rx * 0.35f, ry * 0.25f, C(0.85f, 0.85f, 0.95f, 0.45f));
        }

        private static void DrawBranchCoral(Shapes s, float x, float y, Color4 c)
        {
            s.DrawLine(new Vector2(x, y), new Vector2(x, y + 70), c, 7f);
            s.DrawLine(new Vector2(x, y + 30), new Vector2(x - 30, y + 65), c, 6f);
            s.DrawLine(new Vector2(x, y + 45), new Vector2(x + 28, y + 85), c, 6f);
            s.DrawLine(new Vector2(x - 30, y + 65), new Vector2(x - 34, y + 92), c, 5f);
            var tip = Lighten(c, 0.4f);
            s.DrawCircle(new Vector2(x, y + 72), 7, tip);
            s.DrawCircle(new Vector2(x - 34, y + 94), 6, tip);
            s.DrawCircle(new Vector2(x + 28, y + 87), 6, tip);
        }

        private static void DrawBrainCoral(Shapes s, float x, float y)
        {
            s.DrawCircleGradient(new Vector2(x, y + 10), 40, C(1f, 0.6f, 0.75f), C(0.85f, 0.3f, 0.55f));
            var line = C(0.65f, 0.15f, 0.4f);
            s.DrawCircleOutline(new Vector2(x - 14, y + 16), 10, line);
            s.DrawCircleOutline(new Vector2(x + 12, y + 24), 9, line);
            s.DrawCircleOutline(new Vector2(x - 2, y + 36), 7, line);
        }

        private static void DrawTubeCoral(Shapes s, float x, float y)
        {
            for (int k = 0; k < 3; k++)
            {
                float x0 = x + k * 20f;
                float h = 50f + (k % 2) * 25f;
                s.DrawRectGradient(x0, y, 16, h, C(0.5f, 0.2f, 0.7f), C(0.8f, 0.4f, 0.95f));
                s.DrawEllipse(new Vector2(x0 + 8f, y + h), 8, 4, C(0.3f, 0.1f, 0.45f));
            }
        }

        private static void DrawScallop(Shapes s, float x, float y)
        {
            s.DrawRect(x - 5, y - 8, 10, 5, C(0.9f, 0.5f, 0.6f));
            s.DrawCircleGradient(new Vector2(x, y), 13, C(1f, 0.8f, 0.85f), C(0.95f, 0.55f, 0.65f));
            for (int k = -2; k <= 2; k++)
            {
                float a = MathF.PI / 2f + k * 0.5f;
                s.DrawLine(new Vector2(x, y - 4), new Vector2(x + MathF.Cos(a) * 12f, y - 4 + MathF.Sin(a) * 12f),
                           C(0.8f, 0.4f, 0.5f), 1f);
            }
        }

        private static void DrawSpiralShell(Shapes s, float x, float y)
        {
            s.DrawEllipseGradient(new Vector2(x, y), 14, 10, C(1f, 0.9f, 0.7f), C(0.85f, 0.6f, 0.35f));
            s.DrawCircleOutline(new Vector2(x + 3, y), 6, C(0.6f, 0.4f, 0.2f));
            s.DrawCircleOutline(new Vector2(x + 4, y), 3, C(0.6f, 0.4f, 0.2f));
        }
    }
}