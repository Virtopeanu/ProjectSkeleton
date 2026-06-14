namespace TheAdventure;

// AI-generated
// This readonly record struct stores the input state for one frame.
// Program.cs will read the keyboard, then pass an InputState object to Game.cs.
//
// This keeps SDL-specific keyboard code outside the main game logic.
public readonly record struct InputState(
    bool MoveLeft,
    bool MoveRight,
    bool Jump,
    bool Restart);
// end AI-generated