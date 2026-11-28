using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Core;
using SpongeBobBurgerCatcher.Graphics;
using SpongeBobBurgerCatcher.Objects;
using static SpongeBobBurgerCatcher.Graphics.Col;
using SpongeBobBurgerCatcher.Effects;

namespace SpongeBobBurgerCatcher.GameLogic
{
    /// <summary>
    /// Owns every object in the world and defines the draw order
    /// (background, burgers, SpongeBob). Update(dt) advances everything by deltaTime,
    /// spawns burgers, processes catches (AABB collision) and applies score / lives.
    /// Reset() restores the start state (used by Start and Restart).
    /// </summary>
    public sealed class Scene
    {
        private const float FlashDuration = 0.35f;

        public UnderwaterBackground Background { get; } = new();
        public SpongeBob Player { get; } = new();
        public ScoreManager Stats { get; } = new();
        public TimerManager Timer { get; } = new();

        public ParticleSystem Particles { get; } = new();
        public IReadOnlyList<ScorePopup> Popups => _popups;

        /// <summary>Screen flash after a catch (0 = none, 1 = strongest). Drawn by the HUD.</summary>
        public float FlashAmount => FlashTime / FlashDuration;
        public Color4 FlashColor { get; private set; }
        public float FlashTime { get; private set; }

        private readonly List<Burger> _burgers = new();
        private readonly List<ScorePopup> _popups = new();
        private readonly BurgerSpawner _spawner = new();

        public Scene() => Reset();

        public void Reset()
        {
            Player.X = Game.WorldWidth / 2f;
            Player.FacingLeft = false;
            _burgers.Clear();
            _popups.Clear();
            Particles.Clear();
            Stats.Reset();
            Timer.Reset();
            _spawner.Reset();
            FlashTime = 0f;
        }

        public void Update(float dt, float moveDir)
        {
            Background.Update(dt);
            Player.Update(dt, moveDir);
            Timer.Update(dt);
            _spawner.Update(dt, _burgers);

            foreach (var b in _burgers) b.Update(dt);

            ProcessCatches();

            // Remove caught burgers and burgers that fell off the bottom of the screen
            _burgers.RemoveAll(b => !b.Active || b.Position.Y < -80f);

            foreach (var p in _popups) p.Update(dt);
            _popups.RemoveAll(p => p.Expired);
             Particles.Update(dt);

            if (FlashTime > 0f) FlashTime = MathF.Max(0f, FlashTime - dt);
        }

        /// <summary>AABB test of SpongeBob against every burger. Each burger is handled once.</summary>
        private void ProcessCatches()
        {
            Box player = Collision.PlayerBox(Player);

            foreach (var b in _burgers)
            {
                if (!b.Active) continue;
                if (!Collision.Overlap(player, Collision.BurgerBox(b))) continue;

                b.Active = false;                                   // processed exactly once
                var at = new Vector2(b.Position.X, b.Position.Y + 50f);

                                switch (b.Type)
                {
                    case BurgerType.Normal:
                        Stats.AddScore(b.ScoreValue);
                        Player.TriggerCatch();
                        Particles.EmitNormalCatch(b.Position);
                        _popups.Add(new ScorePopup("+10", at, C(0.6f, 1f, 0.4f)));
                        break;

                    case BurgerType.Rotten:
                        Stats.LoseLife();
                        Flash(C(1f, 0.1f, 0.1f));
                        Particles.EmitRottenPuff(b.Position);
                        _popups.Add(new ScorePopup("-1 LIFE", at, C(1f, 0.35f, 0.3f)));
                        break;

                    case BurgerType.Golden:
                        Stats.AddScore(b.ScoreValue);
                        Player.TriggerCatch();
                        Flash(C(1f, 0.85f, 0.2f));
                        Particles.EmitGoldenBurst(b.Position);
                        _popups.Add(new ScorePopup("+30 GOLD!", at, C(1f, 0.9f, 0.2f)));
                        break;
                }
            }
        }

        private void Flash(Color4 color)
        {
            FlashColor = color;
            FlashTime = FlashDuration;
        }

        public void Draw(Shapes s)
        {
            Background.Draw(s);
            foreach (var b in _burgers) b.Draw(s);
            Player.Draw(s);
            Particles.Draw(s);
            s.Model = Matrix4.Identity;
        }
    }
}