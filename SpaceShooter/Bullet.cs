using Microsoft.Xna.Framework.Graphics;
using SpaceShooter.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceShooter
{
    internal class Bullet : PhysicalObject
    {
        public Bullet(Texture2D texture, float X, float Y) : base(texture, X, Y, 0, 5f)
            { }

        public void Update()
        {
            vector.Y -= speed.Y;

            if (vector.Y < 0)
                isAlive = false;
        }
    }
}
