using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpaceShooter.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceShooter.PowerUps
{
    internal abstract class PowerUp : PhysicalObject
    {
        public PowerUp(Texture2D texture, float X, float Y, float speedX, float speedY) : base(texture, X, Y, 0, speedY)
        { }
        public abstract int Kostnad { get; }
        public abstract string Beskrivning { get; }
        public abstract void Apply(Player player);
        public abstract bool Buy(Player player);

        public virtual void Update(GameWindow window)
        {
            vector.Y += speed.Y;
            
            if (vector.Y > window.ClientBounds.Height)
                isAlive = false;
        }
    }
}
