using System.Text.Json;

namespace TheAdventure;


// This class loads a simple Tiled JSON map (.tmj).
// It reads:
// - the Ground tile layer as platforms
// - the Coin object layer as coins
// - the Hazards object layer as spikes
// - the Objects object layer as Start and Exit
public static class TiledLevelLoader
{
    // Default gameplay sizes for Tiled point objects.
    // In your map, coins and hazards were placed as points, so their width/height are 0.
    private const float PlayerWidth = 40f;
    private const float PlayerHeight = 60f;
    private const float CoinSize = 32f;
    private const float HazardSize = 32f;
    // AI-generated
    // The spike is drawn as 32x32, but only the center/lower part is dangerous.
    // This makes collisions feel less unfair.
    private const float HazardCollisionWidth = 18f;
    private const float HazardCollisionHeight = 20f;

    // Platform tiles are drawn as full 32x32 images, but their collision box is slightly smaller.
    // This avoids unfair head bumps caused by transparent or decorative tile pixels.
    private const float PlatformCollisionInsetX = 10f;
    private const float PlatformCollisionTopOffset = 8f;
    private const float PlatformCollisionBottomInset = 13f;
    // end AI-generated
    private const float ExitWidth = 45f;
    private const float ExitHeight = 80f;

    // Loads a Tiled .tmj file from disk and converts it into game objects.
    public static TiledLevel Load(string filePath)
    {
        var json = File.ReadAllText(filePath);

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        var tileWidth = root.GetProperty("tilewidth").GetInt32();
        var tileHeight = root.GetProperty("tileheight").GetInt32();

        var platforms = LoadPlatforms(root, tileWidth, tileHeight);
        var coins = LoadCoins(root);
        var hazards = LoadHazards(root);

        var playerStartBounds = LoadPlayerStart(root);
        var exitDoor = LoadExitDoor(root);

        return new TiledLevel(
            playerStartBounds,
            platforms,
            coins,
            hazards,
            exitDoor);
    }

    // Reads the Ground tile layer.
    // Every non-zero tile becomes a solid 32x32 platform.
    private static List<Platform> LoadPlatforms(JsonElement root, int tileWidth, int tileHeight)
    {
        var groundLayer = FindLayer(root, "Ground");

        var layerWidth = groundLayer.GetProperty("width").GetInt32();
        var data = groundLayer.GetProperty("data");

        var platforms = new List<Platform>();

        for (var index = 0; index < data.GetArrayLength(); index++)
        {
            var tileId = data[index].GetInt32();

            if (tileId == 0)
            {
                continue;
            }

            var tileX = index % layerWidth;
            var tileY = index / layerWidth;

            // AI-generated
            // The render rectangle keeps the tile aligned exactly with the Tiled map.
            // The collision rectangle is smaller and starts lower, matching the visible solid part better.
            var renderBounds = new RectangleF(
                tileX * tileWidth,
                tileY * tileHeight,
                tileWidth,
                tileHeight);

            var collisionBounds = new RectangleF(
                renderBounds.X + PlatformCollisionInsetX,
                renderBounds.Y + PlatformCollisionTopOffset,
                renderBounds.Width - PlatformCollisionInsetX * 2f,
                renderBounds.Height - PlatformCollisionTopOffset - PlatformCollisionBottomInset);

            platforms.Add(new Platform(renderBounds, collisionBounds, tileId));
            // end AI-generated
        }

        return platforms;
    }

    // Reads the Coin object layer.
    // Each object becomes one coin.
    private static List<Coin> LoadCoins(JsonElement root)
    {
        var coinLayer = FindLayer(root, "Coin");
        var coins = new List<Coin>();

        foreach (var tiledObject in coinLayer.GetProperty("objects").EnumerateArray())
        {
            var x = GetFloat(tiledObject, "x");
            var y = GetFloat(tiledObject, "y");

            var bounds = new RectangleF(x, y - CoinSize, CoinSize, CoinSize);
            coins.Add(new Coin(bounds, 10));
        }

        return coins;
    }

    // Reads the Hazards object layer.
    // Each object becomes one spike/hazard.
    private static List<Hazard> LoadHazards(JsonElement root)
    {
        var hazardLayer = FindLayer(root, "Hazards");
        var hazards = new List<Hazard>();

        foreach (var tiledObject in hazardLayer.GetProperty("objects").EnumerateArray())
        {
            var x = GetFloat(tiledObject, "x");
            var y = GetFloat(tiledObject, "y");

            // AI-generated
            // Tiled stores each spike as a point.
            // We draw the full 32x32 sprite centered on the point,
            // but use a smaller collision rectangle for fairer gameplay.
            var renderBounds = new RectangleF(
                x - HazardSize / 2f,
                y - HazardSize / 1.2f,
                HazardSize,
                HazardSize);

            var collisionBounds = new RectangleF(
                x - HazardCollisionWidth / 2f,
                y - HazardCollisionHeight / 1.2f,
                HazardCollisionWidth,
                HazardCollisionHeight);

            hazards.Add(new Hazard(renderBounds, collisionBounds));
            // end AI-generated
        }

        return hazards;
    }

    // Finds the Start object from the Objects layer and converts it into the player start rectangle.
    private static RectangleF LoadPlayerStart(JsonElement root)
    {
        var objectsLayer = FindLayer(root, "Objects");
        var startObject = FindObject(objectsLayer, "Start");

        var x = GetFloat(startObject, "x");
        var y = GetFloat(startObject, "y");

        return new RectangleF(x, y - PlayerHeight, PlayerWidth, PlayerHeight);
    }

    // Finds the Exit object from the Objects layer and converts it into an ExitDoor.
    private static ExitDoor LoadExitDoor(JsonElement root)
    {
        var objectsLayer = FindLayer(root, "Objects");
        var exitObject = FindObject(objectsLayer, "Exit");

        var x = GetFloat(exitObject, "x");
        var y = GetFloat(exitObject, "y");

        var bounds = new RectangleF(x, y - ExitHeight, ExitWidth, ExitHeight);
        return new ExitDoor(bounds);
    }

    // Finds a layer by name inside the Tiled map.
    private static JsonElement FindLayer(JsonElement root, string layerName)
    {
        foreach (var layer in root.GetProperty("layers").EnumerateArray())
        {
            var currentName = layer.GetProperty("name").GetString();

            if (currentName == layerName)
            {
                return layer;
            }
        }

        throw new InvalidOperationException($"Tiled layer not found: {layerName}");
    }

    // Finds an object by name inside an object layer.
    private static JsonElement FindObject(JsonElement layer, string objectName)
    {
        foreach (var tiledObject in layer.GetProperty("objects").EnumerateArray())
        {
            var currentName = tiledObject.GetProperty("name").GetString();

            if (currentName == objectName)
            {
                return tiledObject;
            }
        }

        throw new InvalidOperationException($"Tiled object not found: {objectName}");
    }

    // Reads a JSON number as float.
    // Tiled stores object positions as numbers that can contain decimals.
    private static float GetFloat(JsonElement element, string propertyName)
    {
        return (float)element.GetProperty(propertyName).GetDouble();
    }
}