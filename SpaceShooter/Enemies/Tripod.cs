
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpaceShooter.Enemies
{
    internal class Tripod : Enemy
    {
        public Tripod(Texture2D texture, float X, float Y) : base(texture, X, Y, 0f, 0.3f) { }

        public override void Update(GameWindow window)
        {
            vector.Y += speed.Y * 10;

            if (vector.Y > window.ClientBounds.Height)
                isAlive = false;
        }
    }
}
