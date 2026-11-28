using OpenTK.Mathematics;

namespace SpongeBobBurgerCatcher.Graphics
{
    /// <summary>Small color helpers so drawing code stays short and readable.</summary>
    public static class Col
    {
        public static Color4 C(float r, float g, float b, float a = 1f) => new Color4(r, g, b, a);

        /// <summary>Moves a color toward white by t (0 = same, 1 = white).</summary>
        public static Color4 Lighten(Color4 c, float t)
            => new Color4(c.R + (1f - c.R) * t, c.G + (1f - c.G) * t, c.B + (1f - c.B) * t, c.A);
    }
}