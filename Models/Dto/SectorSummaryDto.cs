using System.Text.Json.Serialization;

namespace EnergyDashboardAPI.Models.Dto
{
    public class SectorSummaryDto()
    {
        [JsonPropertyName("Name")]
        public string Name { get; set;} = string.Empty;
        [JsonPropertyName("DisplayName")]
        public string DisplayName { get; set; } = string.Empty;
        [JsonPropertyName("EnergySources")]
        public IEnumerable<EnergySource> EnergySources { get; set; } = [];
    }
}