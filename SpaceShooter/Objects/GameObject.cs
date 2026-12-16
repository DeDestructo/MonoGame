    using Microsoft.Xna.Framework;
    using Microsoft.Xna.Framework.Graphics;
    using Microsoft.Xna.Framework.Input;

    namespace SpaceShooter.Objects
    {
        internal class GameObject
        {
            protected Texture2D texture; // texturen
            protected Vector2 vector; // koordinater

            public GameObject(Texture2D texture, float X, float Y) 
            {
                this.texture = texture;
                vector.X = X;
                vector.Y = Y;
            }

            // rita ut bilder
            public virtual void Draw(SpriteBatch spriteBatch)
            {
                spriteBatch.Draw(texture, vector, Color.White);
            }

            // egenskaper
            public float X
            {
                get { return vector.X; }
            }

            public float Y
            { 
                get { return vector.Y; } 
            }

            public float Width
            {
                get { return texture.Width; }
            }

            public float Height
            {
                get { return texture.Height; }
            }
        }
    }
