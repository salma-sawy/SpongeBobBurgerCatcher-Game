using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Graphics;
using static SpongeBobBurgerCatcher.Graphics.Col;

namespace SpongeBobBurgerCatcher.Objects
{
    public enum BurgerType { Normal, Rotten, Golden }

    /// <summary>The colors of the burger layers. Each burger type supplies its own set.</summary>
    public sealed class BurgerColors
    {
        public Color4 BunLight, BunDark, Seed, Lettuce, Cheese, Patty, PattyDark;
    }

    /// <summary>
    /// Normal burger AND base class of RottenBurger / GoldenBurger.
    /// Local origin = center of the burger. DrawLayers draws: top bun + sesame seeds,
    /// lettuce, bottom bun, patty, cheese. Subclasses add their own extras.
    ///
    /// TRANSLATION: Position.Y -= FallSpeed * dt.
    /// ROTATION   : Angle += RotationSpeed * dt (rotates around the burger's center).
    /// SCALING    : Scale (used for pop animations).
    /// </summary>
    public class Burger
    {
        public const float HalfWidth = 44f;     // used later for collision
        public const float HalfHeight = 37f;

        public Vector2 Position;
        public float FallSpeed;                 // world units per SECOND (downward)
        public float RotationSpeed;             // radians per SECOND
        public float Angle;
        public float Scale = 1f;
        public float Age;                       // seconds alive (drives sparkle animation)
        public bool Active = true;

        public virtual BurgerType Type => BurgerType.Normal;
        public virtual int ScoreValue => 10;

        private static readonly BurgerColors NormalColors = new()
        {
            BunLight = C(1f, 0.78f, 0.35f), BunDark = C(0.8f, 0.5f, 0.15f), Seed = C(1f, 0.95f, 0.8f),
            Lettuce = C(0.3f, 0.8f, 0.2f), Cheese = C(1f, 0.85f, 0.1f),
            Patty = C(0.55f, 0.3f, 0.15f), PattyDark = C(0.35f, 0.18f, 0.08f),
        };

        protected virtual BurgerColors Colors => NormalColors;

        private static readonly Vector2[] SeedPositions =
        {
            new(-22, 26), new(-8, 32), new(8, 30), new(22, 25), new(-14, 18), new(14, 19), new(0, 24),
        };

        public Burger(Vector2 position, float fallSpeed, float rotationSpeed)
        {
            Position = position; FallSpeed = fallSpeed; RotationSpeed = rotationSpeed;
        }

        public virtual void Update(float dt)
        {
            Position.Y -= FallSpeed * dt;
            Angle += RotationSpeed * dt;
            Age += dt;
        }

        public void Draw(Shapes s)
        {
            // rotate about own center -> scale -> move to world position
            s.Model = Transformations.Compose(
                Transformations.Rotation(Angle, Vector2.Zero),
                Transformations.Scaling(Scale, Scale, Vector2.Zero),
                Transformations.Translation(Position.X, Position.Y));
            DrawBody(s);
            s.Model = Matrix4.Identity;
        }

        protected virtual void DrawBody(Shapes s) => DrawLayers(s, Colors);

        protected static void DrawLayers(Shapes s, BurgerColors c)
        {
            // Top bun (dome) + sesame seeds
            s.DrawEllipseGradient(new Vector2(0, 14), 42, 22, c.BunLight, c.BunDark);
            foreach (var p in SeedPositions) s.DrawEllipse(p, 3, 2, c.Seed);

            // Lettuce: a row of overlapping circles
            s.DrawRect(-42, -8, 84, 6, c.Lettuce);
            for (int i = -4; i <= 4; i++) s.DrawCircle(new Vector2(i * 10f, -2f), 7, c.Lettuce);

            // Bottom bun, patty, then cheese draped over the patty
            s.DrawEllipseGradient(new Vector2(0, -28), 42, 10, c.BunLight, c.BunDark);
            s.DrawEllipseGradient(new Vector2(0, -15), 44, 9, c.Patty, c.PattyDark);
            s.DrawRect(-40, -10, 80, 5, c.Cheese);
            s.DrawTriangle(new Vector2(-30, -9), new Vector2(-12, -9), new Vector2(-21, -19), c.Cheese);
            s.DrawTriangle(new Vector2(14, -9), new Vector2(32, -9), new Vector2(23, -18), c.Cheese);
        }
    }
}