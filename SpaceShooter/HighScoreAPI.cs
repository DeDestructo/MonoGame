using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SpaceShooter.Objects;

namespace SpaceShooter
{
    internal static class HighScoreAPI
    {


        private static readonly HttpClient client = new HttpClient
        {
            BaseAddress = new Uri("http://54.152.39.222:8080/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        public static async Task<List<TopPlayer>> GetHighScoresAsync()
        {
            var highscores = await client.GetFromJsonAsync<List<TopPlayer>>("api/scores");

            return highscores ?? new List<TopPlayer>();
        }

        public static async Task<TopPlayer> PostHighScoreAsync(TopPlayer player)
        {
            throw new NotImplementedException();
        }
    }
}
