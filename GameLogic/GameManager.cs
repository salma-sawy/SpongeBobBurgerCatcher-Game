using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Core;
using SpongeBobBurgerCatcher.Graphics;

namespace SpongeBobBurgerCatcher.GameLogic
{
    /// <summary>
    /// The state machine: Menu -> Playing <-> Paused -> GameOver -> (R) Playing.
    /// Owns the Scene and the global game-speed multiplier. Ends the round when
    /// lives or time run out. All text and icons are drawn by Hud.
    /// </summary>
    public sealed class GameManager
    {
        public const float MinSpeed = 0.5f;
        public const float MaxSpeed = 2.5f;
        public const float SpeedStep = 0.25f;

        public GameState State { get; private set; } = GameState.Menu;
        public float GameSpeed { get; private set; } = 1f;
        public Scene Scene { get; } = new();

        private readonly Hud _hud = new();
        private float _clock;      // real time, only for blinking text and menu animation

        public void Update(float dt, Input input)
        {
            dt = MathF.Min(dt, 0.1f);   // cap huge frame times (window drag, breakpoints)
            _clock += dt;

            if (input.SpeedUpPressed)   GameSpeed = Math.Clamp(GameSpeed + SpeedStep, MinSpeed, MaxSpeed);
            if (input.SpeedDownPressed) GameSpeed = Math.Clamp(GameSpeed - SpeedStep, MinSpeed, MaxSpeed);

            if (input.RestartPressed && State != GameState.Menu)
            {
                StartNewGame();
                return;
            }

            switch (State)
            {
                case GameState.Menu:
                    Scene.Background.Update(dt);
                    if (input.StartPressed) StartNewGame();
                    break;

                case GameState.Playing:
                    if (input.PausePressed) { State = GameState.Paused; break; }

                    // Scaled time: every movement is still "speed * dt", just a bigger or smaller dt
                    Scene.Update(dt * GameSpeed, input.MoveDirection);

                    if (Scene.Stats.IsOutOfLives || Scene.Timer.Expired)
                        State = GameState.GameOver;
                    break;

                case GameState.Paused:
                    if (input.PausePressed) State = GameState.Playing;
                    break;

                case GameState.GameOver:
                    Scene.Background.Update(dt);
                    break;
            }
        }

        private void StartNewGame()
        {
            Scene.Reset();
            State = GameState.Playing;
        }

        public void Draw(Shapes s)
        {
            Scene.Draw(s);
            _hud.Draw(s, State, Scene, GameSpeed, _clock);
            s.Model = Matrix4.Identity;
        }
    }
}