
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpaceShooter.Enemies
{
    internal class Mine : Enemy
    {
        public Mine(Texture2D texture, float X, float Y) : base(texture, X, Y, 2, 3)
        {  }

        private int reward = 1;
        private int hp = 1;

        public override int Reward
        {
            get { return reward; } 
            protected set { reward = value; }
        }

        public override int Hp
        {
            get { return hp; }
            protected set { hp = value; }
        }

        public override void Update(GameWindow window)
        {
            vector.X += speed.X;

            if (vector.X > window.ClientBounds.Width - texture.Width || vector.X < 0)
                speed.X *= -1;

            vector.Y += speed.Y;

            if (vector.Y > window.ClientBounds.Height)
                isAlive = false;
        }
    }
}
