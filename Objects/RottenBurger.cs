using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Graphics;
using static SpongeBobBurgerCatcher.Graphics.Col;

namespace SpongeBobBurgerCatcher.Objects
{
    /// <summary>
    /// Rotten burger: gray-green bun, wilted lettuce, mold spots, slime drips and
    /// wavy "stink" lines (LineStrip). Catching it costs one life.
    /// </summary>
    public sealed class RottenBurger : Burger
    {
        public override BurgerType Type => BurgerType.Rotten;
        public override int ScoreValue => 0;

        private static readonly BurgerColors Palette = new()
        {
            BunLight = C(0.58f, 0.65f, 0.42f), BunDark = C(0.33f, 0.4f, 0.27f), Seed = C(0.7f, 0.7f, 0.5f),
            Lettuce = C(0.55f, 0.5f, 0.15f), Cheese = C(0.6f, 0.7f, 0.25f),
            Patty = C(0.34f, 0.32f, 0.27f), PattyDark = C(0.2f, 0.2f, 0.18f),
        };
        protected override BurgerColors Colors => Palette;

        private static readonly Vector2[] Stink1 = { new(-16, 42), new(-9, 50), new(-16, 58), new(-9, 66) };
        private static readonly Vector2[] Stink2 = { new(8, 44), new(15, 52), new(8, 60), new(15, 68) };

        // x, y, radius
        private static readonly Vector3[] Mold =
        {
            new(-18, 22, 6), new(10, 28, 5), new(24, 18, 4), new(-22, -15, 4), new(16, -29, 5), new(-3, 12, 3),
        };

        public RottenBurger(Vector2 position, float fallSpeed, float rotationSpeed)
            : base(position, fallSpeed, rotationSpeed) { }

        protected override void DrawBody(Shapes s)
        {
            base.DrawBody(s);

            foreach (var m in Mold)
            {
                s.DrawCircle(new Vector2(m.X, m.Y), m.Z, C(0.15f, 0.35f, 0.1f));
                s.DrawCircle(new Vector2(m.X + 1, m.Y + 1), m.Z * 0.5f, C(0.5f, 0.75f, 0.25f));
            }
            s.DrawCircle(new Vector2(-6, 20), 3, C(0.45f, 0.2f, 0.5f));      // purple mold

            // Slime drips
            s.DrawTriangle(new Vector2(-38, -30), new Vector2(-30, -30), new Vector2(-34, -48), C(0.5f, 0.75f, 0.2f, 0.9f));
            s.DrawTriangle(new Vector2(26, -32), new Vector2(34, -32), new Vector2(30, -45), C(0.5f, 0.75f, 0.2f, 0.9f));

            // Stink lines
            s.DrawLineStrip(Stink1, C(0.5f, 0.8f, 0.2f));
            s.DrawLineStrip(Stink2, C(0.5f, 0.8f, 0.2f));
        }
    }
}