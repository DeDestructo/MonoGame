using SpaceShooter.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SpaceShooter
{
    internal enum EnemyType
    {
        Mine,
        Tripod,
        SmartTripod,
        Boss
    }

    internal class WaveManager
    {
        public int CurrentWave { get; private set; } = 1;

        public int WaveType => (CurrentWave - 1) % 5 + 1;

        public bool IsWaveComplete(List<Enemy> enemies, Dictionary<EnemyType, int> remainingEnemies)
        {
            return enemies.Count == 0 &&
                   remainingEnemies.Values.All(amount => amount == 0);
        }

        public void NextWave()
        {
            CurrentWave++;
        }

        public void ResetWave()
        {
            CurrentWave = 1;
        }

        public int GetSpawnChance()
        {
            if (CurrentWave > 3)    // Efter våg 3 ska det alltid returnera 100 (1 av 100 chans)
            {
                return 100;
            }

            return Math.Max(30, 150 - (CurrentWave * 15));
        }

        public Dictionary<EnemyType, int> GetWaveConfiguration()
        {
            int amount = 2 * CurrentWave;

            return WaveType switch
            {
                1 => new Dictionary<EnemyType, int>
                {
                    { EnemyType.Mine, 5 + amount }
                },

                2 => new Dictionary<EnemyType, int>
                {
                    { EnemyType.Mine, 2 + amount },
                    { EnemyType.Tripod, 2 + amount }
                },

                3 => new Dictionary<EnemyType, int>
                {
                    { EnemyType.SmartTripod, 3 + amount },
                    { EnemyType.Tripod, 3 + amount }
                },

                4 => new Dictionary<EnemyType, int>
                {
                    { EnemyType.SmartTripod, 4 + amount },
                    { EnemyType.Tripod, 3 + amount }
                },

                5 => new Dictionary<EnemyType, int>
                {
                    { EnemyType.Boss, 1 }
                },

                _ => new Dictionary<EnemyType, int>()   // default
            };
        }
    }
}