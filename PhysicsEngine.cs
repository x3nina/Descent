namespace Descent;

public class PhysicsEngine
{
    private readonly List<Entity.Bullet> bullets = new();

    public IReadOnlyList<Entity.Bullet> Bullets => bullets;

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
}