namespace Descent.Entity;

public abstract class Entity
{
    public float Speed { get; protected set; }
    public int MaxHealth { get; protected set; }
    public int Health { get; protected set; }
    public bool IsAlive => Health > 0;

    public Sprite Sprite { get; }
    public Rectangle CollisionBox { get; protected set; }
    public Rectangle Hitbox { get; protected set; }

    protected Entity(
        Vector2 startPosition,
        int maxHealth,
        Sprite sprite,
        Rectangle? collisionBox = null,
        Rectangle? hitbox = null)
    {
        Sprite = sprite;
        Sprite.Position = startPosition;
        MaxHealth = maxHealth;
        Health = maxHealth;
        CollisionBox = collisionBox ?? new Rectangle(0, 0, sprite.SourceRectangle.Width, sprite.SourceRectangle.Height);
        Hitbox = hitbox ?? CollisionBox;
    }

    public void TakeDamage(int amount)
    {
        if (amount > 0)
        {
            Health = Math.Max(0, Health - amount);
        }
    }

    public abstract void Update(GameTime gameTime);
    //public abstract void Draw(SpriteBatch spriteBatch);
}