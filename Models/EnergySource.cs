using System.Text.Json.Serialization;

namespace EnergyDashboardAPI.Models
{
    public class EnergySource(string name, decimal amount)
    {
        [JsonPropertyName("Name")]
        public string Name { get; private set; } = name;
        [JsonPropertyName("Amount")]

        public decimal Amount { get; private set; } = amount;
    }
}