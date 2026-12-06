namespace Descent.Entity;

public class Bullet
{
    public const float Speed = 600f;
    public const int Size = 64;

    public Sprite Sprite { get; }
    private Vector2 Velocity { get; }

    public Bullet(Texture2D texture, Vector2 position, Vector2 direction)
    {
        Sprite = new Sprite(texture, new Rectangle(128, 128 * 3, Size, Size))
        {
            Position = position,
            Rotation = MathF.Atan2(direction.Y, direction.X) + MathHelper.PiOver2 + MathHelper.Pi
        };
        Sprite.CenterOrigin();
        Velocity = direction * Speed;
    }

    public void Update(GameTime gameTime)
    {
        Sprite.Position += Velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }
}
