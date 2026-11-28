using OpenTK.Mathematics;

namespace SpongeBobBurgerCatcher.Graphics
{
    /// <summary>
    /// Reusable transformation matrices. Every method returns a Matrix4 that is
    /// uploaded as "uniform mat4 uModel" and applied in the VERTEX SHADER.
    ///
    /// ORDER RULE (OpenTK row-vector convention): in A * B, A is applied FIRST.
    /// Rotating/scaling/reflecting/shearing "about a pivot" = move the pivot to
    /// the origin, transform, move it back:  T(-pivot) * M * T(+pivot).
    /// </summary>
    public static class Transformations
    {
        // 1) TRANSLATION: moves an object by (x, y)
        public static Matrix4 Translation(float x, float y)
            => Matrix4.CreateTranslation(x, y, 0f);

        // 2) ROTATION: turns an object by 'radians' around the pivot point
        public static Matrix4 Rotation(float radians, Vector2 pivot)
            => AboutPivot(Matrix4.CreateRotationZ(radians), pivot);

        // 3) SCALING: grows/shrinks an object around the pivot point
        public static Matrix4 Scaling(float sx, float sy, Vector2 pivot)
            => AboutPivot(Matrix4.CreateScale(sx, sy, 1f), pivot);

        // 4a) REFLECTION: mirrors left<->right across the vertical line x = pivot.X.
        //     Matrix diag(-1, 1, 1, 1): x' = -x, y' = y.
        public static Matrix4 ReflectionX(Vector2 pivot)
            => AboutPivot(new Matrix4(
                -1f, 0f, 0f, 0f,
                 0f, 1f, 0f, 0f,
                 0f, 0f, 1f, 0f,
                 0f, 0f, 0f, 1f), pivot);

        // Returns the mirror matrix when 'facingLeft' is true, otherwise identity
        public static Matrix4 FlipIf(bool facingLeft, Vector2 pivot)
            => facingLeft ? ReflectionX(pivot) : Matrix4.Identity;

        // 4b) SHEARING along X: x' = x + k * y  (the base stays still, the top leans)
        //     Row-vector convention: the shear factor sits in M21.
        public static Matrix4 ShearX(float k, Vector2 pivot)
            => AboutPivot(new Matrix4(
                1f, 0f, 0f, 0f,
                k,  1f, 0f, 0f,
                0f, 0f, 1f, 0f,
                0f, 0f, 0f, 1f), pivot);

        /// <summary>Chains matrices left-to-right: the first one is applied first.</summary>
        public static Matrix4 Compose(params Matrix4[] steps)
        {
            Matrix4 result = Matrix4.Identity;
            foreach (var m in steps) result = result * m;
            return result;
        }

        private static Matrix4 AboutPivot(Matrix4 m, Vector2 pivot)
            => Matrix4.CreateTranslation(-pivot.X, -pivot.Y, 0f) * m *
               Matrix4.CreateTranslation(pivot.X, pivot.Y, 0f);
    }
}