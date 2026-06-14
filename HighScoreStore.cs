namespace TheAdventure;

// This class saves and loads the high score from a text file on disk.
// It implements IHighScoreStore, so Game.cs does not need to know file-system details.
public sealed class HighScoreStore : IHighScoreStore
{
    // The path to the high-score file.
    private readonly string _filePath;

    // The constructor receives the file path where the high score will be saved.
    public HighScoreStore(string filePath)
    {
        _filePath = filePath;
    }

    // Loads the current high score from disk.
    // If the file does not exist or contains invalid data, we safely return 0.
    public int Load()
    {
        if (!File.Exists(_filePath))
        {
            return 0;
        }

        var text = File.ReadAllText(_filePath);

        if (int.TryParse(text, out var score))
        {
            return score;
        }

        return 0;
    }

    // Saves the given score only if it is better than the current high score.
    public void SaveIfBetter(int score)
    {
        var currentHighScore = Load();

        if (score <= currentHighScore)
        {
            return;
        }

        File.WriteAllText(_filePath, score.ToString());
    }
}