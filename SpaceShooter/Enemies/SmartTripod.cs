using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceShooter.Enemies
{
    internal class SmartTripod : Enemy
    {
        private Player player;

        public SmartTripod(Texture2D texture, float X, float Y, Player player) : base(texture, X, Y, player.SpeedX * 0.5f, 0.3f)
        {
            this.player = player;
        }

        public override void Update(GameWindow window)
        {
            vector.Y += speed.Y * 10;

            float targetX = player.X + player.Width / 2 - Width / 2;

            if (vector.X < targetX)
                vector.X += Math.Min(speed.X, targetX - vector.X);

            else if (vector.X > targetX)
                vector.X -= Math.Min(speed.X, vector.X - targetX);

            if (vector.Y > window.ClientBounds.Height)
                isAlive = false;
        }
    }
}
