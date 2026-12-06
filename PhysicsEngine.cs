namespace Descent;

public class PhysicsEngine
{
    private readonly List<Entity.Bullet> bullets = new();
    private bool playerOverlappingActiveTrap;

    public IReadOnlyList<Entity.Bullet> Bullets => bullets;

    public void CheckTrapCollision(Entity.Player player, Trap trap)
    {
        bool overlappingActiveTrap = trap.IsActive &&
            GetBounds(player.Sprite, player.Hitbox).Intersects(GetBounds(trap.Sprite, trap.CollisionBox));

        if (overlappingActiveTrap && !playerOverlappingActiveTrap)
        {
            trap.Trigger(player);
        }

        playerOverlappingActiveTrap = overlappingActiveTrap;
    }

    public void Shoot(Texture2D texture, Vector2 startPosition, Vector2 targetPosition)
    {
        Vector2 direction = targetPosition - startPosition;
        if (direction.LengthSquared() == 0)
        {
            return;
        }

        bullets.Add(new Entity.Bullet(texture, startPosition, Vector2.Normalize(direction)));
    }

    public void Update(GameTime gameTime, Rectangle roomBounds)
    {
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            Entity.Bullet bullet = bullets[i];
            bullet.Update(gameTime);

            Vector2 position = bullet.Sprite.Position;
            if (position.X < roomBounds.Left ||
                position.X >= roomBounds.Right ||
                position.Y < roomBounds.Top ||
                position.Y >= roomBounds.Bottom)
            {
                bullets.RemoveAt(i);
            }
        }
    }

    private static Rectangle GetBounds(Sprite sprite, Rectangle localBounds)
    {
        int left = (int)MathF.Floor(sprite.Position.X + (localBounds.X - sprite.Origin.X) * sprite.Scale.X);
        int top = (int)MathF.Floor(sprite.Position.Y + (localBounds.Y - sprite.Origin.Y) * sprite.Scale.Y);
        int width = (int)MathF.Ceiling(localBounds.Width * sprite.Scale.X);
        int height = (int)MathF.Ceiling(localBounds.Height * sprite.Scale.Y);

        return new Rectangle(left, top, width, height);
    }
}