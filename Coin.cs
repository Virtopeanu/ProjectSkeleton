namespace TheAdventure;

// This class represents a collectible coin in the level.
// The player can collect coins to increase the score.
public sealed class Coin
{
    // The rectangle that defines the coin position and size.
    // We use Bounds for collision detection and rendering.
    public RectangleF Bounds { get; }

    // The number of points the player receives after collecting this coin.
    public int ScoreValue { get; }

    // True after the player collects this coin.
    // Collected coins will no longer be rendered or counted again.
    public bool IsCollected { get; private set; }

    // The constructor receives the coin rectangle and its score value.
    public Coin(RectangleF bounds, int scoreValue)
    {
        Bounds = bounds;
        ScoreValue = scoreValue;
        IsCollected = false;
    }

    // Marks this coin as collected.
    // We keep this as a method instead of setting IsCollected directly,
    // so the rest of the code is easier to understand.
    public void Collect()
    {
        IsCollected = true;
    }

    // Resets the coin to its original uncollected state.
    // This will be useful when restarting the game.
    public void Reset()
    {
        IsCollected = false;
    }
}