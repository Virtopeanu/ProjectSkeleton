using System.Diagnostics;
using Silk.NET.SDL;
using Silk.NET.Maths;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        var timer = new Stopwatch();
        timer.Start();
        // This tracks total running time and is used to choose animation frames.
        var totalGameTime = TimeSpan.Zero;

        ReadOnlySpan<byte> keyboardState;
        unsafe
        {
            keyboardState = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);
        }

        var ev = new Event();

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer | Sdl.InitGamecontroller |
                                     Sdl.InitJoystick);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Seaside Platform Escape", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 800,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
            );

            if (window == IntPtr.Zero)
            {
                var ex = sdl.GetErrorAsException();
                if (ex != null)
                {
                    throw ex;
                }

                throw new Exception("Failed to create window.");
            }
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        if (renderer == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            if (ex != null)
            {
                throw ex;
            }

            throw new Exception("Failed to create renderer.");
        }

        // This object owns the platformer game state and logic.
        var game = new Game();

        // End-screen buttons shown when the player wins or loses.
        // Their size matches the aspect ratio of the button images better.
        var resultMessageBounds = new RectangleF(210f, 285f, 380f, 100f);
        var restartButtonBounds = new RectangleF(210f, 420f, 180f, 60f);
        var quitButtonBounds = new RectangleF(410f, 420f, 180f, 60f);

        // Load the idle and run sprite sheets for the player.
        // Each image contains multiple 48x48 frames in one horizontal row.
        GameTexture playerIdleTexture;
        GameTexture playerRunTexture;

        // Load the end-screen button images.
        GameTexture newGameButtonTexture;
        GameTexture exitButtonTexture;
        GameTexture youWonTexture;
        GameTexture youLostTexture;

        unsafe
        {
            playerIdleTexture = new GameTexture(
                sdl,
                (Renderer*)renderer,
                Path.Combine("Assets", "character_berie_idle.png"));

            playerRunTexture = new GameTexture(
                sdl,
                (Renderer*)renderer,
                Path.Combine("Assets", "character_berie_run.png"));

            newGameButtonTexture = new GameTexture(
                sdl,
                (Renderer*)renderer,
                Path.Combine("Assets", "button_new_game.png"));

            exitButtonTexture = new GameTexture(
                sdl,
                (Renderer*)renderer,
                Path.Combine("Assets", "button_exit.png"));

            youWonTexture = new GameTexture(
                sdl,
                (Renderer*)renderer,
                Path.Combine("Assets", "you_won.png"));

            youLostTexture = new GameTexture(
                sdl,
                (Renderer*)renderer,
                Path.Combine("Assets", "you_lost.png"));
        }

        // Create simple animations from the loaded sprite sheets.
        // Idle has 4 frames, run has 6 frames.
        var playerIdleAnimation = new AnimatedTexture(
            playerIdleTexture,
            frameWidth: 48,
            frameHeight: 48,
            frameCount: 4,
            duration: TimeSpan.FromMilliseconds(800));

        var playerRunAnimation = new AnimatedTexture(
            playerRunTexture,
            frameWidth: 48,
            frameHeight: 48,
            frameCount: 6,
            duration: TimeSpan.FromMilliseconds(600));

        // Load the coin sprite as an SDL texture.
        // This texture is reused for every coin in the level.
        GameTexture coinTexture;

        // Load the spike sprite as an SDL texture.
        // This texture is reused for every hazard in the level.
        GameTexture spikeTexture;

        // Load the background sprite as an SDL texture.
        // This is drawn first, before every gameplay object.
        GameTexture backgroundTexture;

        // Load the tilemap texture used to draw the Ground layer platforms.
        GameTexture tilemapTexture;

        unsafe
        {
            coinTexture = new GameTexture(
                sdl,
                (Renderer*)renderer,
                Path.Combine("Assets", "coin.png"));

            spikeTexture = new GameTexture(
                sdl,
                (Renderer*)renderer,
                Path.Combine("Assets", "spike.png"));

            backgroundTexture = new GameTexture(
                sdl,
                (Renderer*)renderer,
                Path.Combine("Assets", "background_sky.png"));

            tilemapTexture = new GameTexture(
                sdl,
                (Renderer*)renderer,
                Path.Combine("Assets", "tilemap.png"));    
        }

        bool quit = false;
        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    break;
                }

                switch (ev.Type)
                {
                    case (uint)EventType.Windowevent:
                    {
                        switch (ev.Window.Event)
                        {
                            case (byte)WindowEventID.Shown:
                            case (byte)WindowEventID.Exposed:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Hidden:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Moved:
                            {
                                break;
                            }
                            case (byte)WindowEventID.SizeChanged:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Minimized:
                            case (byte)WindowEventID.Maximized:
                            case (byte)WindowEventID.Restored:
                                break;
                            case (byte)WindowEventID.Enter:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Leave:
                            {
                                break;
                            }
                            case (byte)WindowEventID.FocusGained:
                            {
                                break;
                            }
                            case (byte)WindowEventID.FocusLost:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Close:
                            {
                                break;
                            }
                            case (byte)WindowEventID.TakeFocus:
                            {
                                unsafe
                                {
                                    sdl.SetWindowInputFocus(sdl.GetWindowFromID(ev.Window.WindowID));
                                }

                                break;
                            }
                        }

                        break;
                    }

                    case (uint)EventType.Fingermotion:
                    {
                        break;
                    }

                    case (uint)EventType.Mousemotion:
                    {
                        break;
                    }

                    case (uint)EventType.Fingerdown:
                    {
                        break;
                    }
                    case (uint)EventType.Mousebuttondown:
                    {
                        // When the game is over, the player can click the modal buttons.
                        if (game.State is GameState.Won or GameState.Lost)
                        {
                            var clickPosition = new RectangleF(ev.Button.X, ev.Button.Y, 1f, 1f);

                            if (clickPosition.Intersects(restartButtonBounds))
                            {
                                game.Restart();
                            }
                            else if (clickPosition.Intersects(quitButtonBounds))
                            {
                                quit = true;
                            }
                        }
                        break;
                    }

                    case (uint)EventType.Fingerup:
                    {
                        break;
                    }

                    case (uint)EventType.Mousebuttonup:
                    {
                        break;
                    }

                    case (uint)EventType.Mousewheel:
                    {
                        break;
                    }

                    case (uint)EventType.Keyup:
                    {
                        break;
                    }

                    case (uint)EventType.Keydown:
                    {
                        Console.WriteLine($"Key down: {(KeyCode)ev.Key.Keysym.Scancode}");
                        // Escape closes the game window.
                        if ((KeyCode)ev.Key.Keysym.Scancode == KeyCode.Escape)
                        {
                            quit = true;
                        }
                        break;
                    }
                }
            }

            var elapsed = timer.Elapsed;
            timer.Restart();
            // Accumulate total time so animations can advance smoothly.
            totalGameTime += elapsed;

            // Convert the SDL keyboard state into our own input object.
            // This keeps the game logic independent from SDL-specific key codes.
            var input = new InputState(
                MoveLeft: keyboardState[(byte)KeyCode.A] > 0 ||
                        keyboardState[(byte)KeyCode.Left] > 0,
                MoveRight: keyboardState[(byte)KeyCode.D] > 0 ||
                        keyboardState[(byte)KeyCode.Right] > 0,
                Jump: keyboardState[(byte)KeyCode.Space] > 0 ||
                    keyboardState[(byte)KeyCode.W] > 0 ||
                    keyboardState[(byte)KeyCode.Up] > 0,
                Restart: keyboardState[(byte)KeyCode.R] > 0);

            // Update the platformer game state before rendering.
            game.Update(input, elapsed);

            // Choose a clear end-game message for the window title.
            var endGameMessage = game.State switch
            {
                GameState.Won => "YOU WON - Press R or click Restart",
                GameState.Lost => "YOU LOST - Press R or click Restart",
                _ => "Playing"
            };

            // Update the window title so the player can see the score and current game state.
            // This avoids adding text rendering before the core game is complete.
            unsafe
            {
                sdl.SetWindowTitle(
                    (Window*)window,
                    $"Seaside Platform Escape | {endGameMessage} | Score: {game.Score} | High Score: {game.HighScore}");
            }

            unsafe
            {
                var r = (Renderer *)renderer;

                sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
                sdl.RenderClear(r);

                // Draw the background before all other objects.
                backgroundTexture.Draw(new RectangleF(0f, 0f, Game.WindowWidth, Game.WindowHeight));

                // Draw the exit door.
                DrawRectangle(sdl, r, game.ExitDoor.Bounds, 40, 180, 80);

                // Draw the platforms using the tile graphics selected in Tiled.
                foreach (var platform in game.Platforms)
                {
                    DrawPlatformTile(tilemapTexture, platform);
                }

                // Draw each hazard using the spike sprite.
                foreach (var hazard in game.Hazards)
                {
                    spikeTexture.Draw(hazard.RenderBounds);
                }

                // Draw only coins that were not collected yet.
                foreach (var coin in game.Coins)
                {
                    if (!coin.IsCollected)
                    {
                        coinTexture.Draw(coin.Bounds);
                    }
                }

                // Draw the running animation while the player moves horizontally.
                // Otherwise, draw the idle animation.
                // If the player is facing left, the sprite is flipped horizontally.
                if (game.Player.IsMovingHorizontally)
                {
                    playerRunAnimation.Draw(
                        game.Player.Bounds,
                        totalGameTime,
                        game.Player.IsFacingLeft);
                }
                else
                {
                    playerIdleAnimation.Draw(
                        game.Player.Bounds,
                        totalGameTime,
                        game.Player.IsFacingLeft);
                }

                // Draw the end-game modal on top of the gameplay scene.
                if (game.State is GameState.Won or GameState.Lost)
                {
                    DrawEndGameModal(
                        sdl,
                        r,
                        game.State,
                        resultMessageBounds,
                        restartButtonBounds,
                        quitButtonBounds,
                        youWonTexture,
                        youLostTexture,
                        newGameButtonTexture,
                        exitButtonTexture);
                }

                sdl.RenderPresent(r);
            }

        }

        // Release all loaded textures before destroying the SDL renderer and window.
        playerIdleTexture.Dispose();
        playerRunTexture.Dispose();
        coinTexture.Dispose();
        spikeTexture.Dispose();
        backgroundTexture.Dispose();
        tilemapTexture.Dispose();
        newGameButtonTexture.Dispose();
        exitButtonTexture.Dispose();
        youWonTexture.Dispose();
        youLostTexture.Dispose();

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }

    // Draws one game rectangle using SDL.
    // Game logic uses RectangleF with float values, but SDL needs integer coordinates.
    private static unsafe void DrawRectangle(
        Sdl sdl,
        Renderer* renderer,
        RectangleF rectangle,
        byte red,
        byte green,
        byte blue)
    {
        var destination = new Rectangle<int>(
            (int)rectangle.X,
            (int)rectangle.Y,
            (int)rectangle.Width,
            (int)rectangle.Height);

        sdl.SetRenderDrawColor(renderer, red, green, blue, 255);
        sdl.RenderFillRect(renderer, &destination);
    }

    // Draws a simple modal window when the player wins or loses.
    // The result message is shown in the window title, and the buttons are drawn as images.
    private static unsafe void DrawEndGameModal(
        Sdl sdl,
        Renderer* renderer,
        GameState state,
        RectangleF resultMessageBounds,
        RectangleF restartButtonBounds,
        RectangleF quitButtonBounds,
        GameTexture youWonTexture,
        GameTexture youLostTexture,
        GameTexture newGameButtonTexture,
        GameTexture exitButtonTexture)
    {
        // Main modal window in the center of the screen.
        var modalBounds = new RectangleF(160f, 230f, 480f, 330f);

        // Draw the modal background.
        DrawRectangle(sdl, renderer, modalBounds, 230, 230, 230);

        // Draw a colored header area depending on the game result.
        if (state == GameState.Won)
        {
            DrawRectangle(sdl, renderer, new RectangleF(160f, 230f, 480f, 90f), 80, 180, 100);
        }
        else
        {
            DrawRectangle(sdl, renderer, new RectangleF(160f, 230f, 480f, 90f), 190, 80, 80);
        }

        // Draw a small decorative bar that visually marks the win/loss message area.
        // The actual YOU WON / YOU LOST text is shown in the window title.
        if (state == GameState.Won)
        {
            DrawRectangle(sdl, renderer, new RectangleF(270f, 265f, 260f, 22f), 235, 255, 235);
        }
        else
        {
            DrawRectangle(sdl, renderer, new RectangleF(270f, 265f, 260f, 22f), 255, 235, 235);
        }

        var resultTexture = state == GameState.Won
            ? youWonTexture
            : youLostTexture;

        resultTexture.Draw(resultMessageBounds);

        // Draw the image buttons.
        newGameButtonTexture.Draw(restartButtonBounds);
        exitButtonTexture.Draw(quitButtonBounds);
    }

    // Draws one platform using the exact tile id loaded from Tiled.
    // The tilemap image is 17 columns wide, and each tile is 32x32 pixels.
    private static void DrawPlatformTile(GameTexture tilemapTexture, Platform platform)
    {
        const int tileSize = 32;
        const int tilemapColumns = 17;

        // Tiled stores tile ids starting at 1 for the first tileset.
        // The source image uses zero-based indexing, so we subtract 1.
        var zeroBasedTileId = platform.TileId - 1;

        var sourceColumn = zeroBasedTileId % tilemapColumns;
        var sourceRow = zeroBasedTileId / tilemapColumns;

        var sourceRectangle = new Rectangle<int>(
            sourceColumn * tileSize,
            sourceRow * tileSize,
            tileSize,
            tileSize);

        tilemapTexture.DrawPart(sourceRectangle, platform.RenderBounds);
    }
}
