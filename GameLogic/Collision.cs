using SpongeBobBurgerCatcher.Objects;

namespace SpongeBobBurgerCatcher.GameLogic
{
    /// <summary>Axis-aligned bounding box (AABB) in world units.</summary>
    public readonly struct Box
    {
        public readonly float MinX, MinY, MaxX, MaxY;

        public Box(float minX, float minY, float maxX, float maxY)
        {
            MinX = minX; MinY = minY; MaxX = maxX; MaxY = maxY;
        }
    }

    /// <summary>
    /// 2D AABB collision. Two boxes overlap when they overlap on BOTH axes.
    /// The boxes are a little smaller than the drawings, so a catch feels fair.
    /// </summary>
    public static class Collision
    {
        public static bool Overlap(in Box a, in Box b)
            => a.MinX < b.MaxX && a.MaxX > b.MinX &&
               a.MinY < b.MaxY && a.MaxY > b.MinY;

        /// <summary>SpongeBob's body (not his shoes, not his arms).</summary>
        public static Box PlayerBox(SpongeBob p)
        {
            float halfW = SpongeBob.Width * 0.5f - 8f;
            return new Box(p.X - halfW, p.GroundY + 20f, p.X + halfW, p.GroundY + SpongeBob.Height);
        }

        /// <summary>The burger's box (rotation is ignored: the burger is almost round).</summary>
        public static Box BurgerBox(Burger b)
        {
            float hw = Burger.HalfWidth * 0.8f * b.Scale;
            float hh = Burger.HalfHeight * 0.8f * b.Scale;
            return new Box(b.Position.X - hw, b.Position.Y - hh, b.Position.X + hw, b.Position.Y + hh);
        }
    }
}