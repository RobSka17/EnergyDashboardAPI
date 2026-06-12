using System.Text.Json.Serialization;

namespace EnergyDashboardAPI.Models
{
    public class Sector(
        string name,
        string displayName,
        IEnumerable<EnergySource> energySources)
    {
        [JsonPropertyName("Name")]
        public string Name { get; private set; } = name;
        [JsonPropertyName("DisplayName")]
        public string DisplayName { get; private set; } = displayName;
        [JsonPropertyName("EnergySources")]
        public IEnumerable<EnergySource> EnergySources { get; private set; } = energySources;
    }
}