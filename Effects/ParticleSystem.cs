using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Graphics;
using static SpongeBobBurgerCatcher.Graphics.Col;

namespace SpongeBobBurgerCatcher.Effects
{
    /// <summary>
    /// Creates, updates, draws and removes particles.
    /// Emit*: spawn a burst for one catch type.
    /// Update(dt): move every particle, then delete the expired ones.
    /// Draw(shapes): fade and shrink each particle with its remaining life.
    /// </summary>
    public sealed class ParticleSystem
    {
        private const int MaxParticles = 500;

        private readonly List<Particle> _particles = new();
        private readonly Random _rng = new();

        public int Count => _particles.Count;

        private static readonly Color4[] NormalColors =
            { C(1f, 0.9f, 0.2f), C(1f, 0.65f, 0.15f), C(1f, 1f, 1f), C(1f, 0.8f, 0.4f) };
        private static readonly Color4[] GoldColors =
            { C(1f, 0.85f, 0.1f), C(1f, 1f, 0.6f), C(1f, 0.7f, 0f), C(1f, 1f, 1f) };
        private static readonly Color4[] RottenColors =
            { C(0.45f, 0.7f, 0.2f), C(0.3f, 0.5f, 0.15f), C(0.55f, 0.6f, 0.3f) };

        public void Clear() => _particles.Clear();

        // ---------------------------------------------------------------- emitters

        /// <summary>Normal burger: sparkles and circles flying out in all directions.</summary>
        public void EmitNormalCatch(Vector2 pos)
        {
            for (int i = 0; i < 16; i++)
                Spawn(pos, i % 2 == 0 ? ParticleKind.Star : ParticleKind.Circle, NormalColors,
                      speedMin: 120f, speedMax: 320f, life: 0.5f, lifeVar: 0.4f,
                      size: 6f, sizeVar: 6f, gravity: 250f, drag: 1.5f);
        }

        /// <summary>Rotten burger: a green puff that drifts upward.</summary>
        public void EmitRottenPuff(Vector2 pos)
        {
            for (int i = 0; i < 12; i++)
                Spawn(pos, ParticleKind.Circle, RottenColors,
                      speedMin: 40f, speedMax: 130f, life: 0.7f, lifeVar: 0.5f,
                      size: 8f, sizeVar: 8f, gravity: -60f, drag: 1f);
        }

        /// <summary>Golden burger: big gold burst of stars and dots, plus two expanding rings.</summary>
        public void EmitGoldenBurst(Vector2 pos)
        {
            for (int i = 0; i < 30; i++)
                Spawn(pos, i % 3 == 0 ? ParticleKind.Dot : ParticleKind.Star, GoldColors,
                      speedMin: 150f, speedMax: 450f, life: 0.8f, lifeVar: 0.6f,
                      size: 7f, sizeVar: 8f, gravity: 150f, drag: 1.2f);

            AddRing(pos, 110f, 0.55f);
            AddRing(pos, 70f, 0.8f);
        }

        // ---------------------------------------------------------------- update / draw

        public void Update(float dt)
        {
            foreach (var p in _particles) p.Update(dt);
            _particles.RemoveAll(p => !p.Alive);          // expired particles leave the list
        }

        public void Draw(Shapes s)
        {
            s.Model = Matrix4.Identity;
            foreach (var p in _particles)
            {
                float a = p.Ratio;                         // 1 -> 0 over the particle's life
                var c = new Color4(p.Color.R, p.Color.G, p.Color.B, p.Color.A * a);

                switch (p.Kind)
                {
                    case ParticleKind.Star:
                        float r = p.Size * (0.4f + 0.6f * a);
                        s.DrawStar(p.Position, r, r * 0.4f, c, 4, p.Rotation);
                        break;
                    case ParticleKind.Circle:
                        s.DrawCircle(p.Position, MathF.Max(1f, p.Size * (0.4f + 0.6f * a)), c);
                        break;
                    case ParticleKind.Dot:
                        s.DrawPoint(p.Position, c, MathF.Max(2f, p.Size * a));
                        break;
                    case ParticleKind.Ring:
                        float radius = 8f + p.Size * (1f - a);   // grows from 8 to Size + 8
                        s.DrawCircleOutline(p.Position, radius, c);
                        s.DrawCircleOutline(p.Position, radius - 2f, c);
                        break;
                }
            }
        }

        // ---------------------------------------------------------------- helpers

        private void Spawn(Vector2 pos, ParticleKind kind, Color4[] palette,
                           float speedMin, float speedMax, float life, float lifeVar,
                           float size, float sizeVar, float gravity, float drag)
        {
            if (_particles.Count >= MaxParticles) return;

            float angle = _rng.NextSingle() * MathF.PI * 2f;                      // random direction
            float speed = speedMin + _rng.NextSingle() * (speedMax - speedMin);   // random velocity
            float maxLife = life + _rng.NextSingle() * lifeVar;

            _particles.Add(new Particle
            {
                Position = pos,
                Velocity = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * speed,
                Gravity = gravity,
                Drag = drag,
                Life = maxLife,
                MaxLife = maxLife,
                Size = size + _rng.NextSingle() * sizeVar,
                Rotation = _rng.NextSingle() * MathF.PI,
                Spin = (_rng.NextSingle() - 0.5f) * 8f,
                Color = palette[_rng.Next(palette.Length)],
                Kind = kind,
            });
        }

        private void AddRing(Vector2 pos, float maxRadius, float life)
        {
            if (_particles.Count >= MaxParticles) return;
            _particles.Add(new Particle
            {
                Position = pos,
                Life = life,
                MaxLife = life,
                Size = maxRadius,
                Color = C(1f, 0.9f, 0.3f),
                Kind = ParticleKind.Ring,
            });
        }
    }
}