using System;
using System.Text.Json.Serialization;

namespace SpaceShooter.Objects
{
    internal class TopPlayer
    {
        [JsonPropertyName("id")]
        public Guid ID { get; set; }

        [JsonPropertyName("playerName")]
        public string Name { get; set; }

        [JsonPropertyName("highScore")]
        public int Score { get; set; }

        [JsonPropertyName("date")]
        public DateTime Date { get; set; }
    }
}
