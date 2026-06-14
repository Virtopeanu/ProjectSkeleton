namespace TheAdventure;

// This interface defines the operations needed for high-score persistence.
// Using an interface keeps the game logic separate from the file system details.
public interface IHighScoreStore
{
    // Loads the saved high score from disk.
    int Load();

    // Saves the score only if it is higher than the current saved high score.
    void SaveIfBetter(int score);
}