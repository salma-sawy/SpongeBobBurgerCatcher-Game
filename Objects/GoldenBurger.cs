using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Graphics;
using static SpongeBobBurgerCatcher.Graphics.Col;

namespace SpongeBobBurgerCatcher.Objects
{
    /// <summary>
    /// Golden power-up burger worth 30 points: golden layers, a pulsing glow
    /// (radial vertex-color gradient) and four orbiting twinkling stars.
    /// </summary>
    public sealed class GoldenBurger : Burger
    {
        public override BurgerType Type => BurgerType.Golden;
        public override int ScoreValue => 30;

        private static readonly BurgerColors Palette = new()
        {
            BunLight = C(1f, 0.95f, 0.5f), BunDark = C(0.95f, 0.65f, 0.05f), Seed = C(1f, 0.55f, 0.05f),
            Lettuce = C(0.85f, 0.85f, 0.2f), Cheese = C(1f, 0.7f, 0f),
            Patty = C(0.8f, 0.5f, 0.05f), PattyDark = C(0.5f, 0.3f, 0f),
        };
        protected override BurgerColors Colors => Palette;

        public GoldenBurger(Vector2 position, float fallSpeed, float rotationSpeed)
            : base(position, fallSpeed, rotationSpeed) { }

        protected override void DrawBody(Shapes s)
        {
            Matrix4 saved = s.Model;

            // Glow behind the burger, pulsing with a Scaling matrix applied before the burger's matrix
            float pulse = 1f + 0.15f * MathF.Sin(Age * 4f);
            s.Model = Transformations.Compose(Transformations.Scaling(pulse, pulse, Vector2.Zero), saved);
            s.DrawCircleGradient(Vector2.Zero, 64, C(1f, 0.9f, 0.3f, 0.55f), C(1f, 0.8f, 0f, 0f));
            s.Model = saved;

            base.DrawBody(s);

            // Shine on the bun
            s.DrawEllipse(new Vector2(-16, 28), 8, 3, C(1f, 1f, 1f, 0.6f));

            // Orbiting sparkles
            for (int i = 0; i < 4; i++)
            {
                float a = Age * 1.5f + i * MathF.PI / 2f;
                var pos = new Vector2(MathF.Cos(a) * 54f, MathF.Sin(a) * 42f);
                float size = 4f + 5f * MathF.Abs(MathF.Sin(Age * 5f + i));
                s.DrawStar(pos, size, size * 0.35f, C(1f, 1f, 0.7f), 4, Age * 2f);
            }
        }
    }
}