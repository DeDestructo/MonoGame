using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceShooter.PowerUps
{
    internal class MerHealthPointsPowerup : PowerUp
    {
        private string beskrivning = "Få plus +1 HP. Det låter dig kunna överleva 1 extra slag. Max HP du kan ha är 6";
        private int kostnad = 10;

        public MerHealthPointsPowerup(Texture2D texture, float X, float Y, float speedX, float speedY) : base(texture, X, Y, speedX, speedY)
        {  }

        public override int Kostnad 
        { 
            get { return kostnad; } 
        }
        
        public override string Beskrivning
        {
            get { return beskrivning; } 
        }

        public override void Apply(Player player)
        {
            player.HealthPoints++;
        }

        public override bool Buy(Player player)
        {
            if (player.Points >= kostnad)
            {
                if (player.HealthPoints < 6)
                {
                    player.Points -= kostnad;
                    Apply(player);
                    return true;
                }
                else
                    return false;
            }

            else
                return false;
        }
    }
}
