namespace TheAdventure;

// This class represents the player character.
// It stores the player's position, size, velocity, and movement logic.
public sealed class Player
{
    // Horizontal movement speed in pixels per second.
    private const float MoveSpeed = 280f;

    // Initial upward speed when the player jumps.
    // Negative value means "up" because screen Y coordinates grow downward.
    private const float JumpVelocity = -650f;

    // Gravity acceleration in pixels per second squared.
    // This pulls the player downward over time.
    private const float Gravity = 1800f;

    // The player's current collision rectangle.
    // We use this for rendering and collision detection.
    public RectangleF Bounds { get; private set; }

    // Current horizontal velocity.
    // Negative means moving left, positive means moving right.
    public float VelocityX { get; private set; }

    // Current vertical velocity.
    // Negative means moving up, positive means moving down.
    public float VelocityY { get; private set; }

    // True when the player is standing on a platform.
    // The player can only jump when this is true.
    public bool IsOnGround { get; private set; }

    // True when the player is currently moving left or right.
    // The renderer uses this to choose between idle and running animation.
    public bool IsMovingHorizontally => VelocityX != 0f;

    // True when the player should visually face left.
    // The renderer uses this to flip the run/idle sprite horizontally.
    public bool IsFacingLeft { get; private set; }

    // The constructor receives the starting rectangle of the player.
    public Player(RectangleF startBounds)
    {
        Bounds = startBounds;
        VelocityX = 0f;
        VelocityY = 0f;
        IsOnGround = false;
        IsFacingLeft = false;
    }

    // Sets the horizontal movement direction.
    // moveDirection should be:
    // -1 for left
    //  0 for no horizontal movement
    //  1 for right
    //
    // This method also remembers which direction the player is facing.
    // If the player stops moving, they keep facing the last direction.
    public void SetHorizontalMovement(int moveDirection)
    {
        VelocityX = moveDirection * MoveSpeed;

        if (moveDirection < 0)
        {
            IsFacingLeft = true;
        }
        else if (moveDirection > 0)
        {
            IsFacingLeft = false;
        }
    }

    // Makes the player jump if they are currently on the ground.
    public void TryJump()
    {
        if (!IsOnGround)
        {
            return;
        }

        VelocityY = JumpVelocity;
        IsOnGround = false;
    }

    // Applies gravity to the vertical velocity.
    // deltaSeconds is the time passed since the previous frame.
    public void ApplyGravity(float deltaSeconds)
    {
        VelocityY += Gravity * deltaSeconds;
    }

    // Moves the player horizontally using the current horizontal velocity.
    public void MoveHorizontally(float deltaSeconds)
    {
        Bounds = Bounds.WithPosition(
            Bounds.X + VelocityX * deltaSeconds,
            Bounds.Y);
    }

    // Moves the player vertically using the current vertical velocity.
    public void MoveVertically(float deltaSeconds)
    {
        Bounds = Bounds.WithPosition(
            Bounds.X,
            Bounds.Y + VelocityY * deltaSeconds);
    }

    // Moves the player to a specific X position.
    // This will be useful when resolving horizontal collisions.
    public void SetX(float x)
    {
        Bounds = Bounds.WithPosition(x, Bounds.Y);
    }

    // Moves the player to a specific Y position.
    // This will be useful when resolving vertical collisions.
    public void SetY(float y)
    {
        Bounds = Bounds.WithPosition(Bounds.X, y);
    }

    // Stops horizontal movement.
    // This is useful when the player hits a wall.
    public void StopHorizontalMovement()
    {
        VelocityX = 0f;
    }

    // Stops vertical movement.
    // This is useful when the player lands on a platform or hits a ceiling.
    public void StopVerticalMovement()
    {
        VelocityY = 0f;
    }

    // Updates whether the player is currently on the ground.
    public void SetOnGround(bool isOnGround)
    {
        IsOnGround = isOnGround;
    }

    // Resets the player to a starting position.
    // This will be used when the player restarts after winning or losing.
    public void Reset(RectangleF startBounds)
    {
        Bounds = startBounds;
        VelocityX = 0f;
        VelocityY = 0f;
        IsOnGround = false;
        IsFacingLeft = false;
    }
}