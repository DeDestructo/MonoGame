using System;
using System.Text.Json.Serialization;

namespace SpaceShooter.Objects
{
    internal class TopPlayer
    {
        [JsonPropertyName("playerName")]
        public string Name { get; set; }

        [JsonPropertyName("highScore")]
        public int Score { get; set; }

        [JsonPropertyName("date")]
        public DateTime Date { get; set; }
    }
}
