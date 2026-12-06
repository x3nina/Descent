namespace Descent.Entity;

public class Sword
{
    private static readonly TimeSpan SwingDuration = TimeSpan.FromSeconds(0.5);
    private static readonly float SwingArc = MathHelper.ToRadians(120f);

    private enum SwingPhase
    {
        Idle,
        FirstSwing,
        ReverseSwing
    }

    private MouseState previousMouseState;
    private float aimAngle;
    private float phaseProgress;
    private SwingPhase phase;
    private float reverseAimAngle;
    private Vector2 attackDirection;
    private Vector2 reverseAttackDirection;
    private bool reverseFacingLeft;
    private bool reverseSwingQueued;

    public Sprite Sprite { get; }
    public bool IsVisible { get; private set; }
    public bool IsAttacking => phase != SwingPhase.Idle;
    public bool AttackStarted { get; private set; }
    public bool AttackFacingLeft { get; private set; }
    public Vector2 AttackMovement { get; private set; }

    public Sword(Texture2D texture)
    {
        Sprite = new Sprite(texture, new Rectangle(0, 128 * 2, 64, 128))
        {
            Origin = new Vector2(32, 128)
        };
    }

    public void Update(GameTime gameTime, Vector2 playerPosition, MouseState mouseState, bool allowMouseInput)
    {
        Sprite.Position = playerPosition;
        AttackMovement = Vector2.Zero;
        AttackStarted = false;
        bool clickStarted = allowMouseInput &&
            mouseState.LeftButton == ButtonState.Pressed &&
            previousMouseState.LeftButton == ButtonState.Released;

        if (phase == SwingPhase.Idle)
        {
            Vector2 direction = new Vector2(mouseState.X, mouseState.Y) - playerPosition;
            aimAngle = MathHelper.WrapAngle(MathF.Atan2(direction.Y, direction.X) + MathHelper.PiOver2);

            if (clickStarted)
            {
                attackDirection = direction.LengthSquared() > 0
                    ? Vector2.Normalize(direction)
                    : Vector2.UnitX;
                phase = SwingPhase.FirstSwing;
                phaseProgress = 0;
                IsVisible = true;
                Sprite.Rotation = aimAngle - SwingArc * 0.5f;
                AttackStarted = true;
                AttackFacingLeft = direction.X < 0;
            }
        }
        else if (clickStarted && phase == SwingPhase.FirstSwing)
        {
            reverseSwingQueued = true;
            Vector2 direction = new Vector2(mouseState.X, mouseState.Y) - playerPosition;
            reverseAimAngle = MathHelper.WrapAngle(
                MathF.Atan2(direction.Y, direction.X) + MathHelper.PiOver2);
            reverseAttackDirection = direction.LengthSquared() > 0
                ? Vector2.Normalize(direction)
                : Vector2.UnitX;
            reverseFacingLeft = direction.X < 0;
        }

        if (!AttackStarted)
        {
            AdvanceSwing(gameTime.ElapsedGameTime.TotalSeconds);
        }

        if (phase == SwingPhase.Idle)
        {
            Sprite.Rotation = aimAngle;
        }
        previousMouseState = mouseState;
    }

    private void AdvanceSwing(double elapsedSeconds)
    {
        while (elapsedSeconds > 0 && phase != SwingPhase.Idle)
        {
            double duration = SwingDuration.TotalSeconds;
            double step = Math.Min(elapsedSeconds, duration - phaseProgress);
            float previousProgress = phaseProgress;
            phaseProgress += (float)step;
            elapsedSeconds -= step;

            float previousSwingProgress = EaseOut(previousProgress / (float)duration);
            float swingProgress = EaseOut(Math.Min(phaseProgress / (float)duration, 1f));
            bool isReverseSwing = phase == SwingPhase.ReverseSwing;
            float rotationProgress = isReverseSwing ? 1f - swingProgress : swingProgress;
            float startAngle = (isReverseSwing ? reverseAimAngle : aimAngle) - SwingArc * 0.5f;
            Sprite.Rotation = startAngle + SwingArc * rotationProgress;
            Vector2 movementDirection = isReverseSwing ? reverseAttackDirection : attackDirection;
            AttackMovement += movementDirection * (32f * (swingProgress - previousSwingProgress));

            if (phaseProgress >= duration)
            {
                phaseProgress = 0;
                switch (phase)
                {
                    case SwingPhase.FirstSwing:
                        if (reverseSwingQueued)
                        {
                            phase = SwingPhase.ReverseSwing;
                            reverseSwingQueued = false;
                            AttackStarted = true;
                            AttackFacingLeft = reverseFacingLeft;
                        }
                        else
                        {
                            phase = SwingPhase.Idle;
                            IsVisible = false;
                        }
                        break;
                    case SwingPhase.ReverseSwing:
                        phase = SwingPhase.Idle;
                        IsVisible = false;
                        break;
                }
            }
        }
    }

    private static float EaseOut(float progress)
    {
        float remaining = 1f - progress;
        return 1f - remaining * remaining;
    }

    public void FollowPlayer(Vector2 playerPosition)
    {
        Sprite.Position = playerPosition;
    }
}
