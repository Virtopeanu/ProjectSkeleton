namespace TheAdventure;

// This class contains the main game state.
// It owns the player, platforms, coins, hazards, exit door, score, high score,
// collision logic, win/lose logic, and restart behavior.

public sealed class Game
{
    // Window size used by the skeleton.
    // We keep these values here so the level is designed for an 800x800 window.
    public const int WindowWidth = 800;
    public const int WindowHeight = 800;

    // The starting position and size of the player.
    // Width and Height define the collision box.
    // The player start position is loaded from the Tiled map.
    private readonly RectangleF _playerStartBounds;

    // The player object.
    // It stores position, velocity, jumping state, and movement data.
    private readonly Player _player;

    // The solid platforms of the level.
    // The player will be able to stand on these.
    private readonly List<Platform> _platforms;

    // The collectible coins in the level.
    // The player must collect all of them before winning.
    private readonly List<Coin> _coins;

    // Dangerous objects.
    // Touching one of these will make the player lose.
    private readonly List<Hazard> _hazards;

    // The exit door.
    // The player wins by touching this after collecting all coins.
    private readonly ExitDoor _exitDoor;

    // The current state of the game: Playing, Won, or Lost.
    private GameState _state;

    // Current score for this run.
    private int _score;

    // Stores and loads the best score between game runs.
    private readonly IHighScoreStore _highScoreStore;

    // The best score loaded from disk.
    private int _highScore;

    // Creates a new game instance and loads the level data from the Tiled map.
    public Game()
    {
        // Load the level layout from the Tiled JSON map.
        var level = TiledLevelLoader.Load(Path.Combine("Assets", "Level1.tmj"));

        // Store the player start position so Restart() can reuse it.
        _playerStartBounds = level.PlayerStartBounds;

        // Create the player at the start position loaded from Tiled.
        _player = new Player(_playerStartBounds);

        // Copy the loaded level objects into the game state.
        _platforms = level.Platforms.ToList();
        _coins = level.Coins.ToList();
        _hazards = level.Hazards.ToList();
        _exitDoor = level.ExitDoor;

        _state = GameState.Playing;
        _score = 0;

        // Load the saved high score when the game starts.
        _highScoreStore = new HighScoreStore("highscore.txt");
        _highScore = _highScoreStore.Load();
    }
    
    // Returns the current game state.
    // Later Program.cs can use this for debugging or window title updates.
    public GameState State => _state;

    // Returns the current score.
    // Later we will display or save this.
    public int Score => _score;

    // Returns the best score loaded from disk.
    public int HighScore => _highScore;

    // Returns the player.
    // Later the renderer will use this to draw the player.
    public Player Player => _player;

    // Returns the platforms.
    // IReadOnlyList means outside code can read the list but should not modify it directly.
    public IReadOnlyList<Platform> Platforms => _platforms;

    // Returns the coins.
    // Later the renderer will draw only coins that are not collected.
    public IReadOnlyList<Coin> Coins => _coins;

    // Returns the hazards.
    public IReadOnlyList<Hazard> Hazards => _hazards;

    // Returns the exit door.
    public ExitDoor ExitDoor => _exitDoor;

    // Restarts the game to the initial state.
    // We will call this when the player presses R after winning or losing.
    public void Restart()
    {
        _player.Reset(_playerStartBounds);

        foreach (var coin in _coins)
        {
            coin.Reset();
        }

        _state = GameState.Playing;
        _score = 0;
    }

    // Updates the game using the current input and the time passed since the last frame.
    // This method is part of the game loop: input -> update -> render.
    //
    // input contains the buttons pressed by the player.
    // elapsedTime tells us how much time passed since the previous frame.
    public void Update(InputState input, TimeSpan elapsedTime)
    {
        // Convert elapsed time to seconds because movement speeds are in pixels per second.
        var deltaSeconds = (float)elapsedTime.TotalSeconds;

        // Avoid very large movement jumps if the game window freezes for a moment.
        // This keeps the physics more stable.
        if (deltaSeconds > 0.05f)
        {
            deltaSeconds = 0.05f;
        }

        // Pattern matching / switch on the current game state.
        // While Playing, we update the player.
        // While Won or Lost, we only allow restart.
        switch (_state)
        {
            case GameState.Playing:
                UpdatePlaying(input, deltaSeconds);
                break;

            case GameState.Won:
            case GameState.Lost:
                if (input.Restart)
                {
                    Restart();
                }

                break;

            default:
                throw new InvalidOperationException($"Unknown game state: {_state}");
        }
    }

    // Handles the gameplay update while the game is in the Playing state.
    private void UpdatePlaying(InputState input, float deltaSeconds)
    {
        // Decide horizontal movement direction from input.
        // -1 means left, 1 means right, 0 means no movement.
        var moveDirection = 0;

        if (input.MoveLeft)
        {
            moveDirection -= 1;
        }

        if (input.MoveRight)
        {
            moveDirection += 1;
        }

        // Apply horizontal movement to the player.
        _player.SetHorizontalMovement(moveDirection);

        // Jump only if the player is on the ground.
        if (input.Jump)
        {
            _player.TryJump();
        }

        // Gravity is always applied while playing.
        _player.ApplyGravity(deltaSeconds);

        // Move on the X axis first, then fix horizontal collisions.
        _player.MoveHorizontally(deltaSeconds);
        ResolveHorizontalCollisions();

        // Move on the Y axis second, then fix vertical collisions.
        _player.MoveVertically(deltaSeconds);
        ResolveVerticalCollisions();

        // Check if the player collected any coins.
        CollectCoins();

        // Check whether the player reached the exit.
        CheckWinCondition();

        if (_state != GameState.Playing)
        {
            return;
        }

        // Check whether the player touched a hazard.
        CheckLoseCondition();
    }

    // Resolves collisions after the player moved horizontally.
    // This prevents the player from moving through the sides of platforms.
    private void ResolveHorizontalCollisions()
    {
        foreach (var platform in _platforms)
        {
            if (!_player.Bounds.Intersects(platform.CollisionBounds))
            {
                continue;
            }

            if (_player.VelocityX > 0f)
            {
                // The player is moving right, so place them on the left side of the platform.
                _player.SetX(platform.CollisionBounds.Left - _player.Bounds.Width);
            }
            else if (_player.VelocityX < 0f)
            {
                // The player is moving left, so place them on the right side of the platform.
                _player.SetX(platform.CollisionBounds.Right);
            }

            _player.StopHorizontalMovement();
        }
    }

    // Resolves collisions after the player moved vertically.
    // This prevents the player from falling through platforms or passing through ceilings.
    private void ResolveVerticalCollisions()
    {
        // At the start of the vertical collision check, assume the player is not grounded.
        // If they land on a platform, we set this back to true.
        _player.SetOnGround(false);

        foreach (var platform in _platforms)
        {
            if (!_player.Bounds.Intersects(platform.CollisionBounds))
            {
                continue;
            }

            if (_player.VelocityY > 0f)
            {
                // The player is falling, so place them on top of the platform.
                _player.SetY(platform.CollisionBounds.Top - _player.Bounds.Height);
                _player.SetOnGround(true);
            }
            else if (_player.VelocityY < 0f)
            {
                // The player is jumping upward, so place them below the platform.
                _player.SetY(platform.CollisionBounds.Bottom);
            }

            _player.StopVerticalMovement();
        }
    }

    // Checks every coin and collects it if the player touches it.
    // Collected coins increase the score and are no longer rendered.
    private void CollectCoins()
    {
        foreach (var coin in _coins)
        {
            if (coin.IsCollected)
            {
                continue;
            }

            if (!_player.Bounds.Intersects(coin.Bounds))
            {
                continue;
            }

            coin.Collect();
            _score += coin.ScoreValue;
        }
    }

    // Checks whether the player has won the game.
    // The player wins only after collecting all coins and touching the exit door.
    private void CheckWinCondition()
    {
        var allCoinsCollected = _coins.All(coin => coin.IsCollected);

        if (!allCoinsCollected)
        {
            return;
        }

        if (!_player.Bounds.Intersects(_exitDoor.Bounds))
        {
            return;
        }

        // The player reached the exit after collecting every coin.
        WinGame();
    }

    // Checks whether the player has lost the game.
    // The player loses if they touch any hazard or fall below the screen.
    private void CheckLoseCondition()
    {
        foreach (var hazard in _hazards)
        {
            if (_player.Bounds.Intersects(hazard.CollisionBounds))
            {
                // The player touched a dangerous object.
                LoseGame();
                return;
            }
        }

        if (_player.Bounds.Top > WindowHeight)
        {
            // The player fell below the level.
            LoseGame();
        }
    }

    // Saves the current score and refreshes the in-memory high score.
    private void SaveCurrentScore()
    {
        _highScoreStore.SaveIfBetter(_score);
        _highScore = _highScoreStore.Load();
    }

    // Finishes the game with a win.
    // This method gives the completion bonus, saves the score, and changes the game state.
    private void WinGame()
    {
        _score += 100;
        SaveCurrentScore();
        _state = GameState.Won;
    }

    // Finishes the game with a loss.
    // This method saves the current score and changes the game state.
    private void LoseGame()
    {
        SaveCurrentScore();
        _state = GameState.Lost;
    }
}