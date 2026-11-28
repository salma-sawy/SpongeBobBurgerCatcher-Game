using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using SpongeBobBurgerCatcher.GameLogic;
using SpongeBobBurgerCatcher.Graphics;

namespace SpongeBobBurgerCatcher.Core
{
    /// <summary>
    /// Main window and game loop. OnUpdateFrame = logic (deltaTime),
    /// OnRenderFrame = drawing only. Input is read by Input, the rules and
    /// states live in GameManager.
    /// </summary>
    public sealed class Game : GameWindow
    {
        // Virtual resolution: origin bottom-left, Y up
        public const float WorldWidth = 1280f;
        public const float WorldHeight = 720f;

        private Shader _shader = null!;
        private Renderer _renderer = null!;
        private Shapes _shapes = null!;
        private Input _input = null!;
        private GameManager _manager = null!;

        public Game()
            : base(GameWindowSettings.Default,
                   new NativeWindowSettings
                   {
                       ClientSize = new Vector2i(1280, 720),
                       Title = "SpongeBob Burger Catcher",
                       APIVersion = new Version(3, 3),
                       Profile = ContextProfile.Core,
                       Flags = ContextFlags.ForwardCompatible
                   })
        {
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(0.05f, 0.45f, 0.75f, 1f);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            GL.Enable(EnableCap.ProgramPointSize);

            string dir = AppContext.BaseDirectory;
            _shader = new Shader(Path.Combine(dir, "Shaders", "vertex.glsl"),
                                 Path.Combine(dir, "Shaders", "fragment.glsl"));
            _renderer = new Renderer(_shader);
            _shapes = new Shapes(_renderer);
            _input = new Input(KeyboardState);
            _manager = new GameManager();

            _renderer.SetProjection(
                Matrix4.CreateOrthographicOffCenter(0, WorldWidth, 0, WorldHeight, -1, 1));
            _renderer.PixelsPerUnit = Size.X / WorldWidth;
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);
            float deltaTime = (float)args.Time;

            if (_input.ExitHeld) { Close(); return; }

            _manager.Update(deltaTime, _input);
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);
            GL.Clear(ClearBufferMask.ColorBufferBit);

            _manager.Draw(_shapes);

            SwapBuffers();
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            // Letterbox: keep 16:9 so circles stay circles
            float target = WorldWidth / WorldHeight;
            int w = e.Width, h = (int)(e.Width / target);
            if (h > e.Height) { h = e.Height; w = (int)(h * target); }
            GL.Viewport((e.Width - w) / 2, (e.Height - h) / 2, w, h);

            if (_renderer != null) _renderer.PixelsPerUnit = w / WorldWidth;
        }

        protected override void OnUnload()
        {
            _renderer.Dispose();
            _shader.Dispose();
            base.OnUnload();
        }
    }
}