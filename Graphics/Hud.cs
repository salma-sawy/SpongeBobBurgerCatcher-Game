using System.Globalization;
using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Core;
using SpongeBobBurgerCatcher.GameLogic;
using SpongeBobBurgerCatcher.Objects;
using static SpongeBobBurgerCatcher.Graphics.Col;

namespace SpongeBobBurgerCatcher.Graphics
{
    /// <summary>
    /// Everything that is drawn on top of the world: status bar (score, timer, speed,
    /// hearts), floating popups, catch flash, and the Menu / Paused / GameOver screens.
    /// Only draws; it never changes the game state.
    /// </summary>
    public sealed class Hud
    {
        private const float W = Game.WorldWidth;
        private const float H = Game.WorldHeight;

        private static readonly Color4 Yellow = C(1f, 0.9f, 0.15f);
        private static readonly Color4 White = C(1f, 1f, 1f);
        private static readonly Color4 Shadow = C(0.05f, 0.1f, 0.25f);
        private static readonly Color4 PanelColor = C(0f, 0.12f, 0.3f, 0.7f);

        private readonly TextRenderer _text = new();
        private readonly Burger[] _legend;

        public Hud()
        {
            // Small burgers shown on the start menu as a legend (same classes as the game)
            _legend = new Burger[]
            {
                new Burger(new Vector2(930, 400), 0f, 0f),
                new RottenBurger(new Vector2(930, 338), 0f, 0f),
                new GoldenBurger(new Vector2(930, 276), 0f, 0f),
            };
            foreach (var b in _legend) b.Scale = 0.6f;
        }

        public void Draw(Shapes s, GameState state, Scene scene, float speed, float clock)
        {
            s.Model = Matrix4.Identity;
            bool blink = (int)(clock * 2f) % 2 == 0;

            if (state != GameState.Menu)
            {
                DrawFlash(s, scene);
                DrawPopups(s, scene);
                DrawStatusBar(s, scene, speed);
            }

            switch (state)
            {
                case GameState.Menu:     DrawMenu(s, clock, blink); break;
                case GameState.Paused:   DrawPaused(s); break;
                case GameState.GameOver: DrawGameOver(s, scene, blink); break;
            }
            s.Model = Matrix4.Identity;
        }

        // ------------------------------------------------------------ playing HUD

        private void DrawStatusBar(Shapes s, Scene scene, float speed)
        {
            s.DrawRectGradient(0, H - 70, W, 70, C(0f, 0.1f, 0.25f, 0.55f), C(0f, 0.1f, 0.25f, 0.85f));

            // Score (left) and game speed (under the score)
            _text.Draw(s, "SCORE " + scene.Stats.Score, 30, H - 44, 5f, Yellow, Shadow);
            string sp = "SPEED X" + speed.ToString("0.00", CultureInfo.InvariantCulture);
            _text.Draw(s, sp, 30, H - 65, 2.4f, C(0.7f, 0.95f, 1f));

            // Timer (center): turns red in the last 10 seconds
            int secs = (int)MathF.Ceiling(scene.Timer.TimeLeft);
            string time = $"TIME {secs / 60}:{secs % 60:00}";
            Color4 timeColor = secs <= 10 ? C(1f, 0.3f, 0.25f) : White;
            _text.DrawCentered(s, time, W / 2f, H - 44, 5f, timeColor, Shadow);

            // Lives (right): filled hearts for lives left, dark hearts for lives lost
            for (int i = 0; i < ScoreManager.MaxLives; i++)
            {
                var c = new Vector2(W - 150 + i * 50, H - 35);
                bool alive = i < scene.Stats.Lives;
                DrawHeart(s, c, 20f, C(0.35f, 0f, 0.05f));
                DrawHeart(s, c, 16f, alive ? C(1f, 0.15f, 0.25f) : C(0.25f, 0.25f, 0.3f));
            }
        }

        /// <summary>Heart = two circles (fan) + a triangle.</summary>
        private static void DrawHeart(Shapes s, Vector2 c, float r, Color4 color)
        {
            s.DrawCircle(c + new Vector2(-0.5f * r, 0.3f * r), 0.62f * r, color);
            s.DrawCircle(c + new Vector2(0.5f * r, 0.3f * r), 0.62f * r, color);
            s.DrawTriangle(c + new Vector2(-1.08f * r, 0.1f * r),
                           c + new Vector2(1.08f * r, 0.1f * r),
                           c + new Vector2(0f, -1.0f * r), color);
        }

        private static void DrawFlash(Shapes s, Scene scene)
        {
            if (scene.FlashAmount <= 0f) return;
            var c = scene.FlashColor;
            s.DrawRect(0, 0, W, H, new Color4(c.R, c.G, c.B, 0.4f * scene.FlashAmount));
        }

        private void DrawPopups(Shapes s, Scene scene)
        {
            foreach (var p in scene.Popups)
                _text.DrawCentered(s, p.Text, Math.Clamp(p.Position.X, 110f, W - 110f), p.Position.Y,
                                   4f, p.Color, Shadow);
        }

        // ------------------------------------------------------------ screens

        private void DrawMenu(Shapes s, float clock, bool blink)
        {
            s.DrawRect(0, 0, W, H, C(0f, 0.1f, 0.25f, 0.4f));

            _text.DrawCentered(s, "SPONGEBOB", W / 2f, 575, 14f, Yellow, C(0.45f, 0.25f, 0.02f));
            _text.DrawCentered(s, "BURGER CATCHER", W / 2f, 490, 9f, White, Shadow);

            // Controls panel
            s.DrawRect(230, 255, 620, 210, PanelColor);
            s.DrawLineLoop(new[] { new Vector2(230, 255), new Vector2(850, 255),
                                   new Vector2(850, 465), new Vector2(230, 465) }, C(1f, 1f, 1f, 0.8f));
            _text.Draw(s, "CONTROLS", 260, 433, 3.5f, C(0.5f, 1f, 1f));
            string[] keys = { "LEFT RIGHT", "SPACE", "R", "+ / -", "ESC" };
            string[] what = { "MOVE SPONGEBOB", "PAUSE OR RESUME", "RESTART", "GAME SPEED", "EXIT" };
            for (int i = 0; i < keys.Length; i++)
            {
                float y = 390 - i * 32;
                _text.Draw(s, keys[i], 260, y, 3.5f, Yellow);
                _text.Draw(s, what[i], 520, y, 3.5f, White);
            }

            // Burger legend panel
            s.DrawRect(880, 255, 250, 210, PanelColor);
            s.DrawLineLoop(new[] { new Vector2(880, 255), new Vector2(1130, 255),
                                   new Vector2(1130, 465), new Vector2(880, 465) }, C(1f, 1f, 1f, 0.8f));
            _text.Draw(s, "BURGERS", 905, 433, 3.5f, C(0.5f, 1f, 1f));
            foreach (var b in _legend) { b.Age = clock; b.Draw(s); }
            s.Model = Matrix4.Identity;
            _text.Draw(s, "+10",    975, 390, 3.5f, C(0.6f, 1f, 0.4f));
            _text.Draw(s, "-1 LIFE", 975, 328, 3.5f, C(1f, 0.4f, 0.35f));
            _text.Draw(s, "+30",    975, 266, 3.5f, Yellow);

            if (blink)
                _text.DrawCentered(s, "PRESS ENTER OR SPACE TO START", W / 2f, 222, 4.5f, White, Shadow);
        }

        private void DrawPaused(Shapes s)
        {
            s.DrawRect(0, 0, W, H, C(0f, 0.1f, 0.25f, 0.5f));
            _text.DrawCentered(s, "PAUSED", W / 2f, 400, 14f, White, Shadow);
            _text.DrawCentered(s, "PRESS SPACE TO RESUME", W / 2f, 330, 4.5f, Yellow, Shadow);
            _text.DrawCentered(s, "R TO RESTART", W / 2f, 285, 3.5f, C(0.7f, 0.95f, 1f), Shadow);
        }

        private void DrawGameOver(Shapes s, Scene scene, bool blink)
        {
            s.DrawRect(0, 0, W, H, C(0.5f, 0f, 0f, 0.45f));
            _text.DrawCentered(s, "GAME OVER", W / 2f, 470, 16f, C(1f, 0.9f, 0.9f), C(0.3f, 0f, 0f));
            string reason = scene.Timer.Expired ? "TIME IS UP" : "OUT OF LIVES";
            _text.DrawCentered(s, reason, W / 2f, 410, 5f, Yellow, Shadow);
            _text.DrawCentered(s, "FINAL SCORE " + scene.Stats.Score, W / 2f, 335, 7f, White, Shadow);
            _text.DrawCentered(s, "BEST " + scene.Stats.HighScore, W / 2f, 280, 4.5f, C(0.7f, 0.95f, 1f), Shadow);
            if (blink)
                _text.DrawCentered(s, "PRESS R TO RESTART", W / 2f, 215, 5f, White, Shadow);
        }
    }
}