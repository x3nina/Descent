namespace Descent;

public class HUD
{
    private readonly Texture2D Texture;
    private readonly Rectangle FullHeartSource = new(0, 128 * 3, 64, 64);
    private readonly Rectangle HalfHeartSource = new(64, 128 * 3, 64, 64);

	public HUD(Texture2D texture)
	{
		Texture = texture;
	}

	public void Draw(SpriteBatch spriteBatch, Entity.Player player)
	{
        int fullHearts = player.Health / 2;
        bool hasHalfHeart = player.Health % 2 != 0;

        spriteBatch.Begin();

        for (int index = 0; index < fullHearts; index++)
        {
            spriteBatch.Draw(
                Texture,
                new Vector2(128 + 64 * index, 92),
                FullHeartSource,
                Color.White);
        }

        if (hasHalfHeart)
        {
            spriteBatch.Draw(
                Texture,
                new Vector2(128 + 64 * fullHearts, 92),
                HalfHeartSource,
                Color.White);
        }


        spriteBatch.End();
	}

	public void Dispose()
	{
		Texture.Dispose();
	}
}