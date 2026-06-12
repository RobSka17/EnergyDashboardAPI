using EnergyDashboardAPI.Models;

namespace EnergyDashboardAPI.Factories
{
    public static class SectorFactory
    {
        private static readonly Sector EmptySector = new(string.Empty, string.Empty, []);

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
            new("sector-a", "Sector A", SectorAEnergySources),
            new("sector-b", "Sector B", SectorBEnergySources),
            new("sector-c", "Sector C", SectorCEnergySources),
            new("sector-d", "Sector D", SectorDEnergySources)
        };

        public static Sector[] GetSectors() => AllSectors;

        public static Sector GetSector(string name)
        {
            try
            {
                if(!AllSectors.Any(s => s.Name == name)) return EmptySector;
                return AllSectors.First(s => s.Name == name);
            }
            catch(Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}