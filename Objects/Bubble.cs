using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Core;
using SpongeBobBurgerCatcher.Graphics;
using static SpongeBobBurgerCatcher.Graphics.Col;

namespace SpongeBobBurgerCatcher.Objects
{
    /// <summary>
    /// A rising air bubble. Bigger bubbles rise faster (different speeds).
    /// TRANSLATION: moves up (Position.Y += speed * dt) and wobbles sideways.
    /// SCALING: grows and shrinks around its own center (Scaling matrix).
    /// </summary>
    public sealed class Bubble
    {
        public Vector2 Position;
        public float Radius;
        private float _speed, _phase, _wobble, _baseX, _time;

        public Bubble(Random rng, bool anywhere)
        {
            Reset(rng, anywhere);
            _time = rng.NextSingle() * 10f;
        }

        private void Reset(Random rng, bool anywhere)
        {
            Radius = 4f + rng.NextSingle() * 12f;
            _speed = 20f + Radius * 4f + rng.NextSingle() * 20f;     // px per SECOND
            _baseX = rng.NextSingle() * Game.WorldWidth;
            _phase = rng.NextSingle() * 6.28f;
            _wobble = 6f + rng.NextSingle() * 14f;
            Position = new Vector2(_baseX, anywhere ? rng.NextSingle() * Game.WorldHeight : -Radius * 2f);
        }

        public void Update(float dt, Random rng)
        {
            _time += dt;
            Position.Y += _speed * dt;
            Position.X = _baseX + MathF.Sin(_time * 1.5f + _phase) * _wobble;
            if (Position.Y > Game.WorldHeight + Radius * 2f) Reset(rng, false);
        }

        public void Draw(Shapes s)
        {
            float k = 1f + 0.12f * MathF.Sin(_time * 3f + _phase);   // pulse
            // Scale around the bubble's own center (local origin), THEN move it.
            s.Model = Transformations.Compose(
                Transformations.Scaling(k, k, Vector2.Zero),
                Transformations.Translation(Position.X, Position.Y));

            s.DrawCircleGradient(Vector2.Zero, Radius, C(0.8f, 0.95f, 1f, 0.05f), C(0.8f, 0.95f, 1f, 0.35f));
            s.DrawCircleOutline(Vector2.Zero, Radius, C(1f, 1f, 1f, 0.7f));
            s.DrawPoint(new Vector2(-Radius * 0.35f, Radius * 0.35f), C(1f, 1f, 1f, 0.9f),
                        MathF.Max(2f, Radius * 0.3f));
        }
    }
}