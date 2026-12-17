using SpaceShooter.Objects;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SpaceShooter
{
    internal static class Highscore
    {
        private static readonly string filePath = Path.Combine(AppContext.BaseDirectory, "highscores.json");

        public static List<TopPlayer> Get()
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "[]");
            }

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<TopPlayer>>(json) ?? new List<TopPlayer>();
        }

        public static void AddHighscore(TopPlayer topPlayer)
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "[]");
            }

            List<TopPlayer> highscores = Get();

            highscores.Add(topPlayer);

            highscores = highscores.OrderByDescending(player => player.Score).ToList();

            string json = JsonSerializer.Serialize(highscores);
            File.WriteAllText(filePath, json);
        }

        public static void CheckHighscore(string playerName, int score)
        {
            List<TopPlayer> highscores = Get();

            TopPlayer existingPlayer = highscores.FirstOrDefault(player => player.Name.Equals(playerName, StringComparison.OrdinalIgnoreCase));

            if (existingPlayer != null)
            {
                if (score <= existingPlayer.Score)
                    return;

                highscores.Remove(existingPlayer);
            }

            TopPlayer newPlayer = new TopPlayer
            {
                Name = playerName,
                Score = score,
                Date = DateTime.Now
            };

            highscores.Add(newPlayer);

            highscores = highscores.OrderByDescending(player => player.Score).ToList();

            string json = JsonSerializer.Serialize(highscores, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }

        public static string GetPlayerName()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "player.json");

            if (!File.Exists(path))
            {
                PLayerInfo newPlayer = new PLayerInfo
                {
                    Name = "ChangeMe"
                };

                string newJson = JsonSerializer.Serialize(newPlayer, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(path, newJson);

                Console.WriteLine("player.json har skapats!");
                Console.WriteLine("Du kan hitta den här: " + path);
                Console.WriteLine("Öppna filen och ändra ditt spelarnamn.");
                Console.WriteLine("Starta sedan om spelet.");

                return null;
            }

            string json = File.ReadAllText(path);

            PLayerInfo player = JsonSerializer.Deserialize<PLayerInfo>(json);

            return player?.Name;
        }
    }
}
