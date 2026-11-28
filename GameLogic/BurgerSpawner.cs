using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Core;
using SpongeBobBurgerCatcher.Objects;

namespace SpongeBobBurgerCatcher.GameLogic
{
    /// <summary>
    /// Creates burgers above the top edge at random X positions, with random type
    /// (65% normal, 25% rotten, 10% golden), speed and spin.
    /// The countdown uses deltaTime, so the spawn rate follows the game speed.
    /// </summary>
    public sealed class BurgerSpawner
    {
        private readonly Random _rng = new();
        private float _timer;

        public void Reset() => _timer = 0.4f;

        public void Update(float dt, List<Burger> burgers)
        {
            _timer -= dt;
            if (_timer > 0f) return;

            burgers.Add(Create());
            _timer = 0.55f + _rng.NextSingle() * 0.6f;      // next burger in 0.55..1.15 s
        }

        private Burger Create()
        {
            float margin = Burger.HalfWidth + 20f;           // keeps the burger fully on screen
            float x = margin + _rng.NextSingle() * (Game.WorldWidth - 2f * margin);
            var pos = new Vector2(x, Game.WorldHeight + Burger.HalfHeight + 30f);
            float spin = (0.5f + _rng.NextSingle()) * (_rng.Next(2) == 0 ? 1f : -1f);   // rad/s

            float roll = _rng.NextSingle();
            if (roll < 0.10f) return new GoldenBurger(pos, 230f + _rng.NextSingle() * 90f, spin * 1.5f);
            if (roll < 0.35f) return new RottenBurger(pos, 150f + _rng.NextSingle() * 90f, spin);
            return new Burger(pos, 140f + _rng.NextSingle() * 80f, spin);
        }
    }
}