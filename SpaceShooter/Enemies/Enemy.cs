using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpaceShooter.Objects;
using SpaceShooter.PowerUps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceShooter.Enemies
{
    internal abstract class Enemy : PhysicalObject
    {
        public Enemy(Texture2D texture, float X, float Y, float speedX, float speedY) : base(texture, X, Y, speedX, speedY)
        {  }

        public abstract int Hp { get; protected set; }

        public abstract int Reward { get; protected set; }

        public void TakeDamage(int damage)
        {
            Hp -= damage;

            if (Hp <= 0)
            {
                Hp = 0;
                IsAlive = false;
            }
        }

        public abstract void Update(GameWindow window);
    }
}
