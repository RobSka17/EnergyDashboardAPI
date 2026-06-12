using EnergyDashboardAPI.Models;
using EnergyDashboardAPI.Models.Dto;

namespace EnergyDashboardAPI.Factories
{
    public static class SectorFactory
    {
        private static readonly EnergySource[] SectorAEnergySources =
        {
            new("Solar", 10000),
            new("Wind", 24000)
        };

        private static readonly EnergySource[] SectorBEnergySources =
        {
            new("Solar", 4000),
            new("Wind", 22000),
            new("Hydro", 12000)
        };

        private static readonly EnergySource[] SectorCEnergySources =
        {
            new("Wind", 20000),
            new("Hydro", 10000),
            new("Nuclear", 12000)
        };

        private static readonly EnergySource[] SectorDEnergySources =
        {
            new("Hydro", 15000),
            new("Nuclear", 8000)
        };

        private static readonly Sector[] AllSectors =
        {
            new("sector-a", "Sector A", SectorAEnergySources, 90),
            new("sector-b", "Sector B", SectorBEnergySources, 88),
            new("sector-c", "Sector C", SectorCEnergySources, 93),
            new("sector-d", "Sector D", SectorDEnergySources, 97)
        };

        public static Sector[] GetAllSectors() => AllSectors;

        public static SectorSummaryDto[] GetSectors() => AllSectors.Select(s =>
            new SectorSummaryDto()
            {
                Name = s.Name,
                DisplayName = s.DisplayName,
                EnergySources = s.EnergySources
            }
        ).ToArray();

        public static SectorDto GetSector(string name)
        {
            try
            {
                if(!AllSectors.Any(s => s.Name == name)) return new SectorDto();
                Sector sector = AllSectors.First(s => s.Name == name);
                return new SectorDto()
                {
                    Name = sector.Name,
                    DisplayName = sector.DisplayName,
                    EnergySources = sector.EnergySources,
                    Efficiency = sector.Efficiency
                };
            }
            catch(Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}