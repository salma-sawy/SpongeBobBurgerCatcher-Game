namespace SpongeBobBurgerCatcher.GameLogic
{
    /// <summary>Score, lives and the best score of this session.</summary>
    public sealed class ScoreManager
    {
        public const int MaxLives = 3;

        public int Score { get; private set; }
        public int Lives { get; private set; } = MaxLives;
        public int HighScore { get; private set; }
        public bool IsOutOfLives => Lives <= 0;

        public void Reset()
        {
            Score = 0;
            Lives = MaxLives;
        }

        public void AddScore(int points)
        {
            Score += points;
            if (Score > HighScore) HighScore = Score;
        }

        public void LoseLife()
        {
            if (Lives > 0) Lives--;
        }
    }
}