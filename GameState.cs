namespace TheAdventure;

// This enum represents the main states of the game.
// We use it so the game knows whether the player is currently playing,
// has won, or has lost.
public enum GameState
{
    // The normal gameplay state.
    // Input, physics, collisions, collectibles, and rendering are active.
    Playing,

    // The player reached the exit after collecting the required coins.
    Won,

    // The player fell off the level or touched a hazard.
    Lost
}