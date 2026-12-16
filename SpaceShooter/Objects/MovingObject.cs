using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace SpaceShooter.Objects
{
    internal class MovingObject : GameObject
    {
        protected Vector2 speed;

        // konstruktor
        public MovingObject(Texture2D texture, float X, float Y, float speedX, float speedY) : base(texture, X, Y )
        {
            speed.X = speedX;
            speed.Y = speedY;
        }


    }
}
