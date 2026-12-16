using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceShooter.PowerUps
{
    internal class LägreCooldownPowerup : PowerUp
    {
        private string beskrivning = "Lägre cooldown på skott, du skjuter snabbare.";
        private int kostnad = 30;

        public LägreCooldownPowerup(Texture2D texture, float X, float Y, float speedX, float speedY) : base(texture, X, Y, speedX, speedY)
        { }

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
            player.BulletCooldown -= 100;
        }

        public override bool Buy(Player player)
        {
            if (player.Points >= kostnad)
            {
                if (player.BulletCooldown >= 180)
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
