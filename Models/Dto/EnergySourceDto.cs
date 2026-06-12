using System.Text.Json.Serialization;

namespace EnergyDashboardAPI.Models.Dto
{
    public class EnergySourceDto()
    {
        [JsonPropertyName("Name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("Amount")]
        public decimal Amount { get; set; }
    }
}