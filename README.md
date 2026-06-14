# TheAdventure - Seaside Escape

TheAdventure - Seaside Escape is a small 2D platformer built in C# on top of the provided ProjectSkeleton starter code.

The player controls a seaside character, jumps across platforms, collects coins, avoids spikes, and reaches the exit. The level is created with Tiled and loaded from a `.tmj` map file. The game includes animated player sprites, score tracking, high-score persistence, win/loss states, and an end screen with restart and quit buttons.

## How to build and run

From the project root, run:

```bash
dotnet build
dotnet run
```

The project targets `.NET 10`.

## Controls

* `A` or `Left Arrow` - move left
* `D` or `Right Arrow` - move right
* `Space`, `W`, or `Up Arrow` - jump
* `R` - restart after winning or losing
* `Escape` - quit the game
* Mouse click - click the `NEW GAME` or `EXIT` buttons on the end screen

## Gameplay

The goal is to collect all coins and then reach the exit.

The player loses if they touch a spike or fall below the level. After winning or losing, the game shows an end screen with a `YOU WON` or `YOU LOST` message and two buttons: `NEW GAME` and `EXIT`.

## Screenshots

![Gameplay screenshot 1](Media/SeasideEscape1.png)

![Gameplay screenshot 2](Media/SeasideEscape2.png)

![Gameplay screenshot 3](Media/SeasideEscape3.png)

## Gameplay video

A short gameplay video is available here:

[Watch gameplay video](Media/SeasideEscape.mp4)

## Implemented features

* Game loop with input, update, and render steps
* Player movement and jumping
* Platform collision
* Tiled map loading from `Assets/Level1.tmj`
* Separate render and collision bounds for platforms and hazards
* Coins, spikes, exit door, win condition, and lose condition
* Score system
* High score saved to disk in `highscore.txt`
* Animated idle and running player sprites
* End screen with `YOU WON` / `YOU LOST`, `NEW GAME`, and `EXIT` UI images

## C# features used

The project demonstrates several C# features, including:

* Interfaces through `IHighScoreStore`
* Generics through `List<T>` and `IReadOnlyList<T>`
* LINQ through collection operations such as checking whether all coins are collected
* Pattern matching with `GameState`
* `IDisposable` through `GameTexture`
* Record structs through `InputState` and `RectangleF`
* JSON parsing through `System.Text.Json` for the Tiled level loader

## Assets

Some visual assets are from **Berie's Adventure Seaside [Game & Assets Pack]** by **Crusenho**.

Used assets include the player sprite, coin, spike, background, and tilemap graphics. Additional UI images were generated or adapted for this project, including the end-screen buttons and result messages.

## AI usage

AI tools were used during development for planning, debugging, code suggestions, and some UI image generation. More details are documented in `AI_USAGE.md`.
