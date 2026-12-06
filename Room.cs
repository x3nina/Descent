namespace Descent;

public class Room
{
    public const int HorizontalInset = 128;
    public const int VerticalInset = 92;

    public Rectangle Bounds { get; }

    public Room(Rectangle viewportBounds)
    {
        int width = viewportBounds.Width - HorizontalInset * 2;
        int height = viewportBounds.Height - VerticalInset * 2;
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("The viewport is too small to contain a room.", nameof(viewportBounds));
        }

        Bounds = new Rectangle(
            viewportBounds.Left + HorizontalInset,
            viewportBounds.Top + VerticalInset,
            width,
            height);
    }

    public void Constrain(Sprite sprite)
    {
        float leftExtent = sprite.Origin.X * sprite.Scale.X;
        float rightExtent = (sprite.SourceRectangle.Width - sprite.Origin.X) * sprite.Scale.X;
        float topExtent = sprite.Origin.Y * sprite.Scale.Y;
        float bottomExtent = (sprite.SourceRectangle.Height - sprite.Origin.Y) * sprite.Scale.Y;

        sprite.Position = new Vector2(
            Math.Clamp(sprite.Position.X, Bounds.Left + leftExtent, Bounds.Right - rightExtent),
            Math.Clamp(sprite.Position.Y, Bounds.Top + topExtent, Bounds.Bottom - bottomExtent));
    }
}
