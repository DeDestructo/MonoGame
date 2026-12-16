using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SpaceShooter
{
    internal class Player : Objects.PhysicalObject
    {
        List<Bullet> bullets;
        Texture2D bulletTexture;
        double timeSinceLastBullet = 0;
        double bulletCooldown = 1000;
        double timeSinceLastHit = 0;
        bool hasIFrames = false;
        int iFrameDuration = 500; 
        int healthPoints = 3;
        bool hitEffectActive = false;
        bool spriteVisible = true;
        double hitEffectStartTime = 0;
        const int blinkInterval = 500 / 3;
        const int invisibleDuration = 100;
        const int blinkCount = 3;

        public static event Action PlayerHit;

        int points = 0;

        public Player(Texture2D texture, float X, float Y, float speedX, float speedY, Texture2D bulletTexture) : base(texture, X , Y, speedX, speedY) 
        {
            bullets = new List<Bullet>();
            this.bulletTexture = bulletTexture;
        }

        public void TakeHit(GameTime gameTime)
        {
            if (hasIFrames || !isAlive)
                return;

            if (healthPoints <= 0)
                isAlive = false;

            timeSinceLastHit = gameTime.TotalGameTime.TotalMilliseconds;

            hitEffectActive = true;
            hitEffectStartTime = gameTime.TotalGameTime.TotalMilliseconds;
            spriteVisible = true;

            PlayerHit?.Invoke();
        }

        public void Reset(float X, float Y, float speedX, float speedY)
        {
            vector.X = X;
            vector.Y = Y;
            speed.X = speedX;
            speed.Y = speedY;

            bullets.Clear();
            timeSinceLastBullet = 0;
            timeSinceLastHit = 0;
            healthPoints = 3;
            hasIFrames = false;
            points = 0;
            isAlive = true;
        }

        public void Update(GameWindow window, GameTime gameTime)
        {
            KeyboardState keyboardState = Keyboard.GetState();

            if (vector.X <= window.ClientBounds.Width - texture.Width && vector.X >= 0)
            {
                if (keyboardState.IsKeyDown(Keys.Right))
                    vector.X += speed.X;
                if (keyboardState.IsKeyDown(Keys.Left))
                    vector.X -= speed.X;
            }

            if (vector.Y <= window.ClientBounds.Height - texture.Height && vector.Y >= 0)
            {
                if (keyboardState.IsKeyDown(Keys.Up))
                    vector.Y -= speed.Y;
                if (keyboardState.IsKeyDown(Keys.Down))
                    vector.Y += speed.Y;
            }

            // Kolla om mellanslaget är aktiverad, om den är det, spelaren ska skjuta 
            if (keyboardState.IsKeyDown(Keys.Space))
            {
                if (gameTime.TotalGameTime.TotalMilliseconds > timeSinceLastBullet + bulletCooldown)
                {
                    Bullet temp = new Bullet(bulletTexture, vector.X + texture.Width / 2, vector.Y);
                    bullets.Add(temp);

                    timeSinceLastBullet = gameTime.TotalGameTime.TotalMilliseconds;
                }
            }

            if (gameTime.TotalGameTime.TotalMilliseconds > timeSinceLastHit + iFrameDuration)
            {
                hasIFrames = false;
            }

            if (hitEffectActive)
            {
                double elapsed = gameTime.TotalGameTime.TotalMilliseconds - hitEffectStartTime;

                if (elapsed >= blinkInterval * blinkCount)
                {
                    hitEffectActive = false;
                    spriteVisible = true;
                }
                else
                {
                    double timeInCycle = elapsed % blinkInterval;

                    spriteVisible = timeInCycle >= invisibleDuration;
                }
            }

            if (keyboardState.IsKeyDown (Keys.Escape))
                isAlive = false;

            // Kolla om skottet är "död" (ska försvinna)
            foreach (Bullet bullet in bullets.ToList())
            {
                bullet.Update();

                if (!bullet.IsAlive)
                    bullets.Remove(bullet);
            }

            if (vector.X < 0)
                vector.X = 0;

            if (vector.X > window.ClientBounds.Width - texture.Width)
                vector.X = window.ClientBounds.Width - texture.Width;

            if (vector.Y < 0)
                vector.Y = 0;

            if (vector.Y > window.ClientBounds.Height - texture.Height)
                vector.Y = window.ClientBounds.Height - texture.Height;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (spriteVisible)
                base.Draw(spriteBatch);

            foreach (Bullet bullet in bullets)
                bullet.Draw(spriteBatch);
        }

        public List<Bullet> Bullets { get { return bullets; } }

        public int Points 
        {
            get { return points; }
            set { points = value; }
        }

        public int HealthPoints
        {
            get { return healthPoints; }
            set { healthPoints = value; }   
        }

        public bool HasIFrames
        {
            get { return hasIFrames; }
            set { hasIFrames = value; }
        }

        public float SpeedX
        {
            get { return speed.X; }
        }

        public double BulletCooldown
        {
            get { return bulletCooldown; }
            set { bulletCooldown = value; }
        }
    }
}
