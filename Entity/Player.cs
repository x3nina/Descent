using System.Net;
using System.Runtime.CompilerServices;

namespace Descent.Entity;

public class Player : Entity
{
    public Sword Sword { get; }

    public Player(Vector2 startPosition, Texture2D texture)
        : base(
            startPosition,
            maxHealth: 8,
            sprite: new Sprite(texture, new Rectangle(0, 128, 128, 128)),
            hitbox: new Rectangle(35, 20, 58, 68))
    {
        Sprite.CenterOrigin();
        Sword = new Sword(texture);
        AddFrames();
    }


    private readonly float diagonal = (float) Math.Sin(45f*(Math.PI/180.0f));
    private KeyboardState previousKBState;
    private Vector2 lastDirection;
    private Vector2 lastPosition;
    private TimeSpan dodgeRollStart;
    private bool dodging = false;

    private void AddFrames()
    {
        //private Dictionary<string, Rectangle> addFrames = new Dictionary<string, Rectangle>();
        Sprite.AddFrame("idle", new Rectangle(0, 128, 128, 128));
        Sprite.AddFrame("moving", new Rectangle(128, 128, 128, 128));
        Sprite.AddFrame("dodging", new Rectangle(256, 128, 128, 128));
    }

    public override void Update(GameTime gameTime)
    {
        Update(gameTime, Mouse.GetState(), allowMouseInput: true);
    }

    public void Update(GameTime gameTime, MouseState mouseState, bool allowMouseInput)
    {
        Speed = 600;
        float deltaSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds; // not forced 60fps
        
        KeyboardState keyboardState = Keyboard.GetState();
        Sword.Update(gameTime, Sprite.Position, mouseState, allowMouseInput);
        if (Sword.AttackStarted)
        {
            Sprite.Effects = Sword.AttackFacingLeft
                ? SpriteEffects.None
                : SpriteEffects.FlipHorizontally;
        }
        
        // dodge roll
        if (Sword.IsAttacking || Sword.AttackMovement != Vector2.Zero)
        {
            Sprite.Position += Sword.AttackMovement;
        }
        else if (dodging)
        {
            Sprite.Position += lastDirection * (2.0f * deltaSeconds);
            if ((gameTime.TotalGameTime - dodgeRollStart) >= TimeSpan.FromSeconds(0.3))
            {
                dodging = false;
            }
        }
        else
        {
            if (keyboardState.IsKeyDown(Keys.Space) && previousKBState.IsKeyUp(Keys.Space) && !dodging)
            {
                Sprite.ChangeFrame("dodging");
                dodgeRollStart = gameTime.TotalGameTime;
                Sprite.Position += lastDirection * (1.5f * deltaSeconds);
                dodging = true;
            }

            // movement WASD
            if(keyboardState.IsKeyDown(Keys.W) && keyboardState.IsKeyDown(Keys.D) && keyboardState.IsKeyUp(Keys.S) && keyboardState.IsKeyUp(Keys.A))
            {
                lastDirection = new Vector2(Speed * diagonal, -Speed * diagonal);
                Sprite.Position += lastDirection * deltaSeconds;
                Sprite.Effects = SpriteEffects.FlipHorizontally;
            }
            else if(keyboardState.IsKeyDown(Keys.W) && keyboardState.IsKeyDown(Keys.A) && keyboardState.IsKeyUp(Keys.S) && keyboardState.IsKeyUp(Keys.D))
            {
                lastDirection = new Vector2(-Speed * diagonal, -Speed * diagonal);
                Sprite.Position += lastDirection * deltaSeconds;
                Sprite.Effects = SpriteEffects.None;
            }
            else if(keyboardState.IsKeyDown(Keys.S) && keyboardState.IsKeyDown(Keys.D) && keyboardState.IsKeyUp(Keys.W) && keyboardState.IsKeyUp(Keys.A))
            {
                lastDirection = new Vector2(Speed * diagonal, Speed * diagonal);
                Sprite.Position += lastDirection * deltaSeconds;
                Sprite.Effects = SpriteEffects.FlipHorizontally;
            }
            else if(keyboardState.IsKeyDown(Keys.S) && keyboardState.IsKeyDown(Keys.A) && keyboardState.IsKeyUp(Keys.W) && keyboardState.IsKeyUp(Keys.D))
            {
                lastDirection = new Vector2(-Speed * diagonal, Speed * diagonal);
                Sprite.Position += lastDirection * deltaSeconds;
                Sprite.Effects = SpriteEffects.None;
            }
            else if(keyboardState.IsKeyDown(Keys.W) && keyboardState.IsKeyUp(Keys.S))
            {
                lastDirection = new Vector2(0, -Speed);
                Sprite.Position += lastDirection * deltaSeconds;
            }
            else if(keyboardState.IsKeyDown(Keys.S) && keyboardState.IsKeyUp(Keys.W))
            {
                lastDirection = new Vector2(0, Speed);
                Sprite.Position += lastDirection * deltaSeconds;
            }
            else if(keyboardState.IsKeyDown(Keys.D) && keyboardState.IsKeyUp(Keys.A))
            {
                lastDirection = new Vector2(Speed, 0);
                Sprite.Position += lastDirection * deltaSeconds;
                Sprite.Effects = SpriteEffects.FlipHorizontally;
            }
            else if(keyboardState.IsKeyDown(Keys.A) && keyboardState.IsKeyUp(Keys.D))
            {
                lastDirection = new Vector2(-Speed, 0);
                Sprite.Position += lastDirection * deltaSeconds;
                Sprite.Effects = SpriteEffects.None;
            }
        }
        
        if (Sword.IsAttacking)
        {
            Sprite.ChangeFrame("moving");
        }
        else if (Sprite.Position == lastPosition)
        {
            Sprite.ChangeFrame("idle");
        }
        else if (!dodging)
        {
            Sprite.ChangeFrame("moving");
        }
        previousKBState = keyboardState;
        lastPosition = Sprite.Position;
        Sword.FollowPlayer(Sprite.Position);
    }
}