namespace TheAdventure;

// AI-generated
// This class represents a solid platform tile in the level.
// It has separate rectangles for rendering and collision.
// The tile can be drawn as 32x32, while the collision box can be adjusted
// to match the visible solid part of the tile.
public sealed class Platform
{
    // The rectangle used to draw the tile image.
    public RectangleF RenderBounds { get; }

    // The rectangle used for player collision.
    public RectangleF CollisionBounds { get; }

    // The Tiled tile id from the Ground layer.
    // This lets us draw the same tile graphic that was used in Tiled.
    public int TileId { get; }

    // Creates a platform with the same render and collision bounds.
    public Platform(RectangleF bounds)
        : this(bounds, bounds, 1)
    {
    }

    // Creates a platform with a specific Tiled tile id.
    public Platform(RectangleF bounds, int tileId)
        : this(bounds, bounds, tileId)
    {
    }

    // Creates a platform with separate render and collision bounds.
    public Platform(RectangleF renderBounds, RectangleF collisionBounds, int tileId)
    {
        RenderBounds = renderBounds;
        CollisionBounds = collisionBounds;
        TileId = tileId;
    }
}
// end AI-generated