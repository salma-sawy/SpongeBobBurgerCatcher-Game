using OpenTK.Mathematics;
using SpongeBobBurgerCatcher.Core;
using SpongeBobBurgerCatcher.Graphics;
using static SpongeBobBurgerCatcher.Graphics.Col;

namespace SpongeBobBurgerCatcher.Objects
{
    /// <summary>
    /// The player. Local origin = on the ground between his feet, +Y up, designed facing RIGHT.
    ///
    /// Transformations used (all matrices, applied in the vertex shader):
    ///   TRANSLATION : X changes with input and deltaTime (+ a small walking bob)
    ///   REFLECTION  : FacingLeft mirrors the whole character (FlipIf)
    ///   SCALING     : squash and stretch pop when a burger is caught (TriggerCatch)
    ///   ROTATION    : legs and arms swing around hip / shoulder pivots (nested matrices)
    /// </summary>
    public sealed class SpongeBob
    {
        public const float BodyScale = 0.85f;
        public const float Width = 112f * BodyScale;     // used later for collision
        public const float Height = 170f * BodyScale;
        private const float PopDuration = 0.25f;

        public float X;
        public float GroundY = 70f;
        public bool FacingLeft;
        public float MoveSpeed = 520f;                   // world units per SECOND

        private bool _moving;
        private float _walk;                             // walk-cycle clock (seconds)
        private float _pop;                              // remaining pop time

        private static readonly Color4 Yellow = C(0.98f, 0.82f, 0.12f);
        private static readonly Color4 Outline = C(0.55f, 0.42f, 0.05f);
        private static readonly Color4 Black = C(0f, 0f, 0f);
        private static readonly Color4 White = C(1f, 1f, 1f);
        private static readonly Color4 Red = C(0.85f, 0.1f, 0.1f);

        private static readonly Vector2[] ToothL = { new(-10, 76), new(0, 76), new(0, 88), new(-10, 88) };
        private static readonly Vector2[] ToothR = { new(0, 76), new(10, 76), new(10, 88), new(0, 88) };
        private static readonly Vector3[] Pores =   // x, y, radius
        {
            new(-38, 150, 3), new(30, 155, 3), new(-45, 125, 4), new(46, 128, 3),
            new(-30, 88, 3), new(36, 84, 4), new(0, 160, 3), new(-8, 82, 3),
        };

        public void TriggerCatch() => _pop = PopDuration;

        public void Update(float dt, float moveDir)
        {
            _moving = MathF.Abs(moveDir) > 0.01f;
            X += moveDir * MoveSpeed * dt;                           // position = speed * deltaTime
            float half = Width / 2f + 10f;
            X = Math.Clamp(X, half, Game.WorldWidth - half);

            if (moveDir < 0f) FacingLeft = true;
            else if (moveDir > 0f) FacingLeft = false;

            _walk += dt * (_moving ? 12f : 2f);
            if (_pop > 0f) _pop = MathF.Max(0f, _pop - dt);
        }

        public void Draw(Shapes s)
        {
            float p = _pop > 0f ? MathF.Sin((1f - _pop / PopDuration) * MathF.PI) : 0f;
            float sx = BodyScale * (1f + 0.15f * p);                 // squash and stretch
            float sy = BodyScale * (1f - 0.10f * p);
            float bob = _moving ? MathF.Abs(MathF.Sin(_walk)) * 5f : 0f;

            // Order: scale (about the feet) -> mirror -> move to world position
            Matrix4 baseM = Transformations.Compose(
                Transformations.Scaling(sx, sy, Vector2.Zero),
                Transformations.FlipIf(FacingLeft, Vector2.Zero),
                Transformations.Translation(X, GroundY + bob));

            float swing = (_moving ? 0.5f : 0.05f) * MathF.Sin(_walk);

            DrawLeg(s, baseM, -22f, swing);
            DrawLeg(s, baseM, 22f, -swing);

            s.Model = baseM;
            DrawBody(s);
            DrawFace(s);

            DrawArm(s, baseM, -1f, -swing);
            DrawArm(s, baseM, 1f, swing);

            s.Model = Matrix4.Identity;
        }

        // Leg = yellow leg + striped sock + black shoe, rotated about the hip
        private static void DrawLeg(Shapes s, Matrix4 baseM, float hipX, float angle)
        {
            s.Model = Transformations.Compose(Transformations.Rotation(angle, new Vector2(hipX, 42f)), baseM);
            s.DrawRect(hipX - 4, 28, 8, 14, Yellow);
            s.DrawRect(hipX - 5, 10, 10, 18, White);
            s.DrawRect(hipX - 5, 22, 10, 2, Red);
            s.DrawRect(hipX - 5, 18, 10, 2, C(0.1f, 0.3f, 0.8f));
            s.DrawEllipse(new Vector2(hipX + 4, 5), 15, 6, Black);
            s.DrawEllipse(new Vector2(hipX + 6, 7), 8, 2, C(0.35f, 0.35f, 0.35f));
        }

        // Arm = line (Bresenham) + hand, rotated about the shoulder
        private static void DrawArm(Shapes s, Matrix4 baseM, float side, float angle)
        {
            var shoulder = new Vector2(56f * side, 100f);
            var hand = new Vector2(56f * side + 16f * side, 66f);
            s.Model = Transformations.Compose(Transformations.Rotation(angle, shoulder), baseM);
            s.DrawLine(shoulder, hand, Yellow, 5f);
            s.DrawCircle(hand, 8, C(1f, 0.88f, 0.2f));
        }

        private static void DrawBody(Shapes s)
        {
            var mid = C(0.99f, 0.86f, 0.2f);

            // Wavy edge: dark bumps (outline), then the yellow fill drawn over them
            s.DrawRect(-57, 73, 114, 96, Outline);
            for (int i = 0; i < 6; i++)
            {
                float y = 82f + i * 15f;
                s.DrawCircle(new Vector2(-56, y), 7, Outline);
                s.DrawCircle(new Vector2(56, y), 7, Outline);
            }
            for (int i = 0; i < 7; i++)
                s.DrawCircle(new Vector2(-48f + i * 16f, 168f), 7, Outline);

            s.DrawRectGradient(-56, 74, 112, 94, C(0.98f, 0.8f, 0.1f), C(1f, 0.93f, 0.28f));
            for (int i = 0; i < 6; i++)
            {
                float y = 82f + i * 15f;
                s.DrawCircle(new Vector2(-56, y), 6, mid);
                s.DrawCircle(new Vector2(56, y), 6, mid);
            }
            for (int i = 0; i < 7; i++)
                s.DrawCircle(new Vector2(-48f + i * 16f, 168f), 6, mid);

            // Pores
            foreach (var p in Pores)
                s.DrawCircle(new Vector2(p.X, p.Y), p.Z, C(0.85f, 0.68f, 0.05f));

            // Pants, shirt, collar, tie
            s.DrawRectGradient(-56, 42, 112, 20, C(0.45f, 0.25f, 0.08f), C(0.58f, 0.34f, 0.12f));
            s.DrawRect(-56, 62, 112, 12, White);
            s.DrawTriangle(new Vector2(-16, 74), new Vector2(-2, 74), new Vector2(-9, 63), C(0.85f, 0.9f, 0.95f));
            s.DrawTriangle(new Vector2(2, 74), new Vector2(16, 74), new Vector2(9, 63), C(0.85f, 0.9f, 0.95f));
            s.DrawTriangle(new Vector2(-5, 68), new Vector2(5, 68), new Vector2(0, 46),
                           C(0.95f, 0.1f, 0.1f), C(0.95f, 0.1f, 0.1f), C(0.6f, 0f, 0f));
            s.DrawRect(-4, 68, 8, 6, Red);
        }

        private static void DrawFace(Shapes s)
        {
            // Eyes: white, blue iris, black pupil, shine, lashes (pupils look toward +X)
            foreach (float ex in new[] { -20f, 20f })
            {
                s.DrawCircle(new Vector2(ex, 136), 20, White);
                s.DrawCircleOutline(new Vector2(ex, 136), 20, Black);
                s.DrawCircle(new Vector2(ex + 4, 134), 9, C(0.2f, 0.55f, 0.95f));
                s.DrawCircle(new Vector2(ex + 5, 134), 5, Black);
                s.DrawPoint(new Vector2(ex + 7, 138), White, 3f);
                s.DrawLine(new Vector2(ex - 8, 155), new Vector2(ex - 12, 166), Black, 2f);
                s.DrawLine(new Vector2(ex, 156), new Vector2(ex, 168), Black, 2f);
                s.DrawLine(new Vector2(ex + 8, 155), new Vector2(ex + 12, 166), Black, 2f);
            }

            // Cheeks (alpha blend from center to edge) and freckles (Points)
            foreach (float cx in new[] { -40f, 40f })
                s.DrawCircleGradient(new Vector2(cx, 96), 10, C(1f, 0.65f, 0.2f, 0.55f), C(1f, 0.65f, 0.2f, 0f));
            foreach (float sgn in new[] { -1f, 1f })
            {
                s.DrawPoint(new Vector2(44f * sgn, 104), C(0.8f, 0.45f, 0.1f), 3f);
                s.DrawPoint(new Vector2(38f * sgn, 108), C(0.8f, 0.45f, 0.1f), 3f);
                s.DrawPoint(new Vector2(46f * sgn, 111), C(0.8f, 0.45f, 0.1f), 3f);
            }

            // Nose
            s.DrawEllipseGradient(new Vector2(4, 112), 5, 12, C(1f, 0.9f, 0.3f), C(0.95f, 0.75f, 0.1f));
            s.DrawCircle(new Vector2(6, 102), 6, C(0.98f, 0.82f, 0.15f));
            s.DrawCircleOutline(new Vector2(6, 102), 6, Outline);

            // Teeth first, then the smile on top of them
            s.DrawRect(-10, 76, 10, 12, White);
            s.DrawRect(0, 76, 10, 12, White);
            s.DrawLineLoop(ToothL, Black);
            s.DrawLineLoop(ToothR, Black);

            // Smile: segments drawn with the Bresenham line, arc y = 102 - 14 * (1 - t^2)
            const int segs = 12;
            Vector2 prev = new Vector2(-34f, 102f);
            for (int i = 1; i <= segs; i++)
            {
                float t = -1f + 2f * i / segs;
                var cur = new Vector2(t * 34f, 102f - 14f * (1f - t * t));
                s.DrawLine(prev, cur, Black, 3f);
                prev = cur;
            }
            s.DrawLine(new Vector2(-34, 102), new Vector2(-39, 106), Black, 2f);   // dimples
            s.DrawLine(new Vector2(34, 102), new Vector2(39, 106), Black, 2f);
        }
    }
}