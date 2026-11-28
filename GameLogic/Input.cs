using OpenTK.Windowing.GraphicsLibraryFramework;

namespace SpongeBobBurgerCatcher.GameLogic
{
    /// <summary>
    /// Translates raw keyboard state into game actions.
    /// Held actions: MoveDirection. One-shot actions (true only on the frame the key
    /// goes down): everything ending in "Pressed". Reading the keyboard only here keeps
    /// the other classes independent of OpenTK's input types.
    /// </summary>
    public sealed class Input
    {
        private readonly KeyboardState _keys;

        public Input(KeyboardState keys) => _keys = keys;

        /// <summary>-1 = left, +1 = right, 0 = none (both keys cancel out).</summary>
        public float MoveDirection
        {
            get
            {
                float d = 0f;
                if (_keys.IsKeyDown(Keys.Left)  || _keys.IsKeyDown(Keys.A)) d -= 1f;
                if (_keys.IsKeyDown(Keys.Right) || _keys.IsKeyDown(Keys.D)) d += 1f;
                return d;
            }
        }

        public bool StartPressed    => _keys.IsKeyPressed(Keys.Enter) || _keys.IsKeyPressed(Keys.Space);
        public bool PausePressed    => _keys.IsKeyPressed(Keys.Space);
        public bool RestartPressed  => _keys.IsKeyPressed(Keys.R);
        public bool ExitHeld        => _keys.IsKeyDown(Keys.Escape);

        // '+' is Shift + '=' on most keyboards, so '=' also counts
        public bool SpeedUpPressed   => _keys.IsKeyPressed(Keys.Equal) || _keys.IsKeyPressed(Keys.KeyPadAdd);
        public bool SpeedDownPressed => _keys.IsKeyPressed(Keys.Minus) || _keys.IsKeyPressed(Keys.KeyPadSubtract);
    }
}