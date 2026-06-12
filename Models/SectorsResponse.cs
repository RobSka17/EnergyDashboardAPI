using System.Text.Json.Serialization;

namespace EnergyDashboardAPI.Models
{
    public class SectorsResponse(IEnumerable<Sector> sectors)
    {
        [JsonPropertyName("Sectors")]
        public IEnumerable<Sector> Sectors { get; private set; } = sectors;
    }
}