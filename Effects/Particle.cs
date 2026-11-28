using OpenTK.Mathematics;

namespace SpongeBobBurgerCatcher.Effects
{
    public enum ParticleKind { Star, Circle, Dot, Ring }

    /// <summary>
    /// One particle. Velocity is in world units per SECOND, so
    /// Position += Velocity * dt is frame-rate independent.
    /// Life counts down in seconds; the particle is removed when it reaches 0.
    /// </summary>
    public sealed class Particle
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Gravity;        // downward acceleration (negative = floats up)
        public float Drag;           // slows the particle down (1/sec)
        public float Life;           // seconds left
        public float MaxLife;        // starting life, used to compute fade and shrink
        public float Size;
        public float Rotation;       // radians
        public float Spin;           // radians per second
        public Color4 Color;
        public ParticleKind Kind;

        public bool Alive => Life > 0f;

        /// <summary>1 when born, 0 when it dies.</summary>
        public float Ratio => Life / MaxLife;

        public void Update(float dt)
        {
            Life -= dt;
            Velocity.Y -= Gravity * dt;
            Velocity *= MathF.Max(0f, 1f - Drag * dt);
            Position += Velocity * dt;
            Rotation += Spin * dt;
        }
    }
}