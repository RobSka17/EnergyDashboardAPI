using System.Text.Json.Serialization;

namespace EnergyDashboardAPI.Models.Dto
{
    public class SectorsDto()
    {
        [JsonPropertyName("Sectors")]
        public IEnumerable<SectorSummaryDto> Sectors { get; set; } = [];
    }
}