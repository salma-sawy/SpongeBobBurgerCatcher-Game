using OpenTK.Mathematics;

namespace SpongeBobBurgerCatcher.GameLogic
{
    /// <summary>Short floating text ("+10") that rises and disappears. Moves with deltaTime.</summary>
    public sealed class ScorePopup
    {
        public const float Life = 0.9f;

        public string Text;
        public Vector2 Position;
        public Color4 Color;
        public float Age;

        public bool Expired => Age >= Life;

        public ScorePopup(string text, Vector2 position, Color4 color)
        {
            Text = text; Position = position; Color = color;
        }

        public void Update(float dt)
        {
            Age += dt;
            Position.Y += 70f * dt;      // rises 70 units per second
        }
    }
}