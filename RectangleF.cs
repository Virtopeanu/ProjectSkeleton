namespace TheAdventure;

// This record struct represents a rectangle using floating-point values.
// We use it for the player, platforms, coins, hazards, and the exit door.
public readonly record struct RectangleF(float X, float Y, float Width, float Height)
{
    // The left side of the rectangle.
    public float Left => X;

    // The right side of the rectangle.
    public float Right => X + Width;

    // The top side of the rectangle.
    public float Top => Y;

    // The bottom side of the rectangle.
    public float Bottom => Y + Height;

    // This method checks whether this rectangle overlaps another rectangle.
    // It will be used for simple collision detection.
    public bool Intersects(RectangleF other)
    {
        return Left < other.Right &&
               Right > other.Left &&
               Top < other.Bottom &&
               Bottom > other.Top;
    }

    // This method creates a new rectangle with a different X and Y,
    // while keeping the same Width and Height.
    public RectangleF WithPosition(float x, float y)
    {
        return this with
        {
            X = x,
            Y = y
        };
    }
}