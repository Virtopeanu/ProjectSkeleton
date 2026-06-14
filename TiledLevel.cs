namespace TheAdventure;

// This class stores the gameplay data loaded from a Tiled map.
// It is a bridge between the Tiled JSON file and our Game class.
public sealed class TiledLevel
{
    // The starting rectangle for the player.
    public RectangleF PlayerStartBounds { get; }

    // All solid platforms created from the Ground tile layer.
    public IReadOnlyList<Platform> Platforms { get; }

    // All coins created from the Coin object layer.
    public IReadOnlyList<Coin> Coins { get; }

    // All hazards created from the Hazards object layer.
    public IReadOnlyList<Hazard> Hazards { get; }

    // The exit door created from the Objects layer.
    public ExitDoor ExitDoor { get; }

    // The constructor receives all data needed by the game.
    public TiledLevel(
        RectangleF playerStartBounds,
        IReadOnlyList<Platform> platforms,
        IReadOnlyList<Coin> coins,
        IReadOnlyList<Hazard> hazards,
        ExitDoor exitDoor)
    {
        PlayerStartBounds = playerStartBounds;
        Platforms = platforms;
        Coins = coins;
        Hazards = hazards;
        ExitDoor = exitDoor;
    }
}