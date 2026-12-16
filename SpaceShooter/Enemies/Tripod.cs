
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpaceShooter.Enemies
{
    internal class Tripod : Enemy
    {
        public Tripod(Texture2D texture, float X, float Y) : base(texture, X, Y, 0f, 0.3f) { }

        private int reward = 3;
        private int hp = 2;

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
            vector.Y += speed.Y * 10;

            if (vector.Y > window.ClientBounds.Height)
                isAlive = false;
        }
    }
}
