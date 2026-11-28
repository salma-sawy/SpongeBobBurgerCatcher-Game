using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Core;
using SpongeBobBurgerCatcher.Graphics;
using static SpongeBobBurgerCatcher.Graphics.Col;

namespace SpongeBobBurgerCatcher.Objects
{
    /// <summary>
    /// Decorative fish swimming horizontally.
    /// TRANSLATION: X += Dir * Speed * dt.
    /// REFLECTION: fish swimming left use the mirror matrix (drawn facing +X).
    /// ROTATION: the tail wags around its joint.
    /// </summary>
    public sealed class Fish
    {
        private float _x;
        private readonly float _y, _speed, _size;
        private readonly int _dir;                 // +1 right, -1 left
        private readonly Color4 _body, _fin;
        private float _wag;

        public Fish(float x, float y, float speed, float size, int dir, Color4 body, Color4 fin)
        {
            _x = x; _y = y; _speed = speed; _size = size; _dir = dir; _body = body; _fin = fin;
        }

        public void Update(float dt)
        {
            _x += _dir * _speed * dt;
            _wag += dt * 8f;
            float margin = 90f * _size;
            if (_dir > 0 && _x > Game.WorldWidth + margin) _x = -margin;
            else if (_dir < 0 && _x < -margin) _x = Game.WorldWidth + margin;
        }

        public void Draw(Shapes s)
        {
            // scale first, then mirror (if swimming left), then place in the world
            Matrix4 baseM = Transformations.Compose(
                Transformations.Scaling(_size, _size, Vector2.Zero),
                Transformations.FlipIf(_dir < 0, Vector2.Zero),
                Transformations.Translation(_x, _y));

            // Tail: rotate around the joint, then apply the body matrix
            var joint = new Vector2(-24f, 0f);
            s.Model = Transformations.Compose(
                Transformations.Rotation(0.35f * MathF.Sin(_wag), joint), baseM);
            s.DrawTriangle(joint, new Vector2(-50f, 17f), new Vector2(-50f, -17f), _fin);

            s.Model = baseM;
            s.DrawTriangle(new Vector2(-8f, 14f), new Vector2(14f, 14f), new Vector2(2f, 29f), _fin);
            s.DrawEllipseGradient(Vector2.Zero, 30, 17, Lighten(_body, 0.35f), _body);
            s.DrawEllipse(new Vector2(3f, 0f), 4, 15, C(1f, 1f, 1f, 0.35f));       // stripe
            s.DrawCircle(new Vector2(17f, 4f), 5, C(1f, 1f, 1f));                  // eye
            s.DrawCircle(new Vector2(19f, 4f), 3, C(0f, 0f, 0f));
        }
    }
}