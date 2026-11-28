namespace SpongeBobBurgerCatcher.GameLogic
{
    /// <summary>Countdown timer driven by deltaTime (never by frame count).</summary>
    public sealed class TimerManager
    {
        public const float RoundSeconds = 60f;

        public float TimeLeft { get; private set; } = RoundSeconds;
        public bool Expired => TimeLeft <= 0f;

        public void Reset() => TimeLeft = RoundSeconds;

        public void Update(float dt)
        {
            if (TimeLeft > 0f) TimeLeft = MathF.Max(0f, TimeLeft - dt);
        }
    }
}