using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SpaceShooter
{
    internal class PLayerInfo
    {
        [JsonPropertyName("playerName")]
        public string Name { get; set; }
    }
}
