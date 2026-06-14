using Silk.NET.Maths;
using Silk.NET.SDL;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace TheAdventure;


// This class wraps one SDL texture created from a PNG image file.
// ImageSharp loads the PNG pixels, then SDL turns those pixels into a renderable texture.
public sealed unsafe class GameTexture : IDisposable
{
    // SDL object used to call SDL functions.
    private readonly Sdl _sdl;

    // SDL renderer used to create and draw the texture.
    private readonly Renderer* _renderer;

    // Native SDL texture pointer.
    // SDL textures are unmanaged resources, so they must be destroyed manually.
    private Texture* _texture;

    // Loads a PNG image file and creates an SDL texture from its pixels.
    public GameTexture(Sdl sdl, Renderer* renderer, string filePath)
    {
        _sdl = sdl;
        _renderer = renderer;

        // Open the image file as a stream.
        using var fileStream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read);

        // Decode the PNG image as RGBA pixels.
        using var image = Image.Load<Rgba32>(fileStream);

        // Copy the decoded pixels into a managed byte array.
        // Each pixel uses 4 bytes: red, green, blue, alpha.
        var pixelData = new byte[image.Width * image.Height * 4];
        image.CopyPixelDataTo(pixelData.AsSpan());

        fixed (byte* data = pixelData)
        {
            // Create a temporary SDL surface from the raw RGBA pixel data.
            var surface = _sdl.CreateRGBSurfaceWithFormatFrom(
                data,
                image.Width,
                image.Height,
                8,
                image.Width * 4,
                (uint)PixelFormatEnum.Rgba32);

            if (surface == null)
            {
                throw new InvalidOperationException($"Failed to create SDL surface from image: {filePath}");
            }

            // Create a GPU texture from the temporary surface.
            _texture = _sdl.CreateTextureFromSurface(_renderer, surface);

            // The surface is no longer needed after the texture is created.
            _sdl.FreeSurface(surface);

            if (_texture == null)
            {
                throw new InvalidOperationException($"Failed to create SDL texture from image: {filePath}");
            }
        }
    }

    // Draws this texture at the given destination rectangle.
    // RectangleF is used for game logic; Rectangle<int> is used by SDL rendering.
    public void Draw(RectangleF destination)
    {
        if (_texture == null)
        {
            throw new ObjectDisposedException(nameof(GameTexture));
        }

        var destinationRectangle = new Rectangle<int>(
            (int)destination.X,
            (int)destination.Y,
            (int)destination.Width,
            (int)destination.Height);

        _sdl.RenderCopy(_renderer, _texture, null, in destinationRectangle);
    }

    // Draws only one part of this texture.
    // This is useful for tilemaps, where one image contains many 32x32 tiles.
    public void DrawPart(Rectangle<int> source, RectangleF destination)
    {
        if (_texture == null)
        {
            throw new ObjectDisposedException(nameof(GameTexture));
        }

        var destinationRectangle = new Rectangle<int>(
            (int)destination.X,
            (int)destination.Y,
            (int)destination.Width,
            (int)destination.Height);

        _sdl.RenderCopy(_renderer, _texture, in source, in destinationRectangle);
    }

    // Draws only one part of this texture and optionally flips it.
    // This is used for animated sprite sheets, where each frame is one part of the image.
    public void DrawPart(
        Rectangle<int> source,
        RectangleF destination,
        RendererFlip flip)
    {
        if (_texture == null)
        {
            throw new ObjectDisposedException(nameof(GameTexture));
        }

        var destinationRectangle = new Rectangle<int>(
            (int)destination.X,
            (int)destination.Y,
            (int)destination.Width,
            (int)destination.Height);

        var rotationCenter = new Silk.NET.SDL.Point(0, 0);

        _sdl.RenderCopyEx(
            _renderer,
            _texture,
            in source,
            in destinationRectangle,
            0.0,
            in rotationCenter,
            flip);
    }

    // Releases the native SDL texture.
    public void Dispose()
    {
        if (_texture == null)
        {
            return;
        }

        _sdl.DestroyTexture(_texture);
        _texture = null;
    }
}