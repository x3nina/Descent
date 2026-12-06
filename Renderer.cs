namespace Descent;

public class Renderer
{
    private readonly GraphicsDevice _graphicsDevice;

    public Renderer(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
    }

    public void Draw(SpriteBatch spriteBatch, Sprite playerSprite, Entity.Sword sword, Sprite rockSprite, Sprite trapSprite, Texture2D bg, IEnumerable<Entity.Bullet> bullets)
    {
        _graphicsDevice.Clear(Color.Black);
        spriteBatch.Begin();

        spriteBatch.Draw(bg, Vector2.Zero, Color.White);

        spriteBatch.Draw(
            rockSprite.Texture,
            rockSprite.Position,
            rockSprite.SourceRectangle,
            rockSprite.Color,
            rockSprite.Rotation,
            rockSprite.Origin,
            rockSprite.Scale,
            rockSprite.Effects,
            rockSprite.LayerDepth);

        spriteBatch.Draw(
            trapSprite.Texture,
            trapSprite.Position,
            trapSprite.SourceRectangle,
            trapSprite.Color,
            trapSprite.Rotation,
            trapSprite.Origin,
            trapSprite.Scale,
            trapSprite.Effects,
            trapSprite.LayerDepth);

        spriteBatch.Draw(
            playerSprite.Texture,
            playerSprite.Position,
            playerSprite.SourceRectangle,
            playerSprite.Color,
            playerSprite.Rotation,
            playerSprite.Origin,
            playerSprite.Scale,
            playerSprite.Effects,
            playerSprite.LayerDepth);

        if (sword.IsVisible)
        {
            Sprite swordSprite = sword.Sprite;
            spriteBatch.Draw(
                swordSprite.Texture,
                swordSprite.Position,
                swordSprite.SourceRectangle,
                swordSprite.Color,
                swordSprite.Rotation,
                swordSprite.Origin,
                swordSprite.Scale,
                swordSprite.Effects,
                swordSprite.LayerDepth);
        }

        foreach (Entity.Bullet bullet in bullets)
        {
            Sprite bulletSprite = bullet.Sprite;
            spriteBatch.Draw(
                bulletSprite.Texture,
                bulletSprite.Position,
                bulletSprite.SourceRectangle,
                bulletSprite.Color,
                bulletSprite.Rotation,
                bulletSprite.Origin,
                bulletSprite.Scale,
                bulletSprite.Effects,
                bulletSprite.LayerDepth);
        }

        spriteBatch.End();
    }
}