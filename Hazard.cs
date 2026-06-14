namespace TheAdventure;

// AI-generated
// This class represents a dangerous object in the level.
// It has separate rectangles for rendering and collision.
// The sprite can stay 32x32, while the collision area can be smaller and fairer.
public sealed class Hazard
{
    // The rectangle used to draw the spike sprite.
    public RectangleF RenderBounds { get; }

    // The smaller rectangle used to check whether the player touches the spike.
    public RectangleF CollisionBounds { get; }

    public Hazard(RectangleF renderBounds, RectangleF collisionBounds)
    {
        RenderBounds = renderBounds;
        CollisionBounds = collisionBounds;
    }
}
// end AI-generated