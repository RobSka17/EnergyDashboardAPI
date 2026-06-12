namespace EnergyDashboardAPI.Models
{
    public class Sector(
        string name,
        string displayName,
        IEnumerable<EnergySource> energySources,
        int efficiency)
    {
        public string Name { get; private set; } = name;
        public string DisplayName { get; private set; } = displayName;
        public IEnumerable<EnergySource> EnergySources { get; private set; } = energySources;
        public int Efficiency { get; private set; } = efficiency;
    }
}