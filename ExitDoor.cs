namespace TheAdventure;

// This class represents the exit door of the level.
// The player wins by reaching this door after collecting all coins.
public sealed class ExitDoor
{
    // The rectangle that defines the exit position and size.
    // We use Bounds for collision detection and rendering.
    public RectangleF Bounds { get; }

    // The constructor receives the rectangle for the exit door.
    public ExitDoor(RectangleF bounds)
    {
        Bounds = bounds;
    }
}