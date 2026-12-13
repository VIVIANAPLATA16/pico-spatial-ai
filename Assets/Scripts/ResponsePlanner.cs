using System.Collections.Generic;
using System.Linq;

public static class ResponsePlanner
{
    // Highest risk first, then people who need help, then population
    public static List<string> CreatePlan(List<FloodZone> zones, float waterLevel)
    {
        return zones
            .OrderByDescending(z => z.GetRisk(waterLevel))
            .ThenByDescending(z => z.needHelp)
            .ThenByDescending(z => z.population)
            .Select(z => Describe(z, waterLevel))
            .ToList();
    }

    private static string Describe(FloodZone zone, float waterLevel)
    {
        RiskLevel risk = zone.GetRisk(waterLevel);
        string action = risk == RiskLevel.High ? "Evacuate"
            : risk == RiskLevel.Medium ? "Prepare evacuation"
            : "Monitor";
        return $"{action}: {zone.zoneName} ({zone.needHelp} need help, {zone.population} people, {risk} risk)";
    }
}
