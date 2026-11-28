using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Graphics;

namespace SpongeBobBurgerCatcher.Objects
{
    /// <summary>
    /// A clump of three seaweed blades. SHEARING: each blade is an ellipse sheared
    /// along X around its base (pivot), so the base stays fixed and the tip sways.
    /// The shear factor changes with time (sin), so it keeps swaying.
    /// </summary>
    public sealed class Seaweed
    {
        private readonly float _x, _baseY, _height, _phase;
        private readonly Color4 _dark, _light;
        private float _time;

        private static readonly float[] BladeDx    = { -14f, 0f, 14f };
        private static readonly float[] BladeScale = { 0.7f, 1f, 0.55f };
        private static readonly float[] BladePhase = { 0.9f, 0f, 1.8f };

        public Seaweed(float x, float baseY, float height, float phase, Color4 dark, Color4 light)
        {
            _x = x; _baseY = baseY; _height = height; _phase = phase; _dark = dark; _light = light;
        }

        public void Update(float dt) => _time += dt;

        public void Draw(Shapes s)
        {
            for (int i = 0; i < 3; i++)
            {
                float h = _height * BladeScale[i];
                var pivot = new Vector2(_x + BladeDx[i], _baseY);
                float lean = 0.30f * MathF.Sin(_time * 1.6f + _phase + BladePhase[i]);

                s.Model = Transformations.ShearX(lean, pivot);
                s.DrawEllipseGradient(new Vector2(pivot.X, _baseY + h * 0.5f), 11, h * 0.5f, _light, _dark);
            }
            s.Model = Matrix4.Identity;
        }
    }
}