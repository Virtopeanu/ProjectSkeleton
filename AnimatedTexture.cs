using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;


// This class represents a simple horizontal sprite sheet animation.
// It assumes the sprite sheet has one row and multiple equally-sized frames.
public sealed class AnimatedTexture
{
    // The texture that contains all frames.
    private readonly GameTexture _texture;

    // Width of one animation frame in pixels.
    private readonly int _frameWidth;

    // Height of one animation frame in pixels.
    private readonly int _frameHeight;

    // Total number of frames in the animation.
    private readonly int _frameCount;

    // Total duration of one full animation loop.
    private readonly TimeSpan _duration;

    // Creates a new animation from an already loaded texture.
    public AnimatedTexture(
        GameTexture texture,
        int frameWidth,
        int frameHeight,
        int frameCount,
        TimeSpan duration)
    {
        _texture = texture;
        _frameWidth = frameWidth;
        _frameHeight = frameHeight;
        _frameCount = frameCount;
        _duration = duration;
    }

    // Draws the correct animation frame based on elapsed time.
    // totalGameTime is used so the animation keeps playing smoothly.
    public void Draw(
        RectangleF destination,
        TimeSpan totalGameTime,
        bool flipHorizontally)
    {
        var frameIndex = GetCurrentFrameIndex(totalGameTime);

        var source = new Rectangle<int>(
            frameIndex * _frameWidth,
            0,
            _frameWidth,
            _frameHeight);

        var flip = flipHorizontally
            ? RendererFlip.Horizontal
            : RendererFlip.None;

        _texture.DrawPart(source, destination, flip);
    }

    // Converts elapsed time into the current frame index.
    private int GetCurrentFrameIndex(TimeSpan totalGameTime)
    {
        var frameDurationMs = _duration.TotalMilliseconds / _frameCount;
        var animationTimeMs = totalGameTime.TotalMilliseconds % _duration.TotalMilliseconds;

        return (int)(animationTimeMs / frameDurationMs);
    }
}