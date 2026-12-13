using UnityEngine;

public enum RiskLevel { Low, Medium, High }

[System.Serializable]
public class FloodZone
{
    public string zoneName;
    public float groundHeight; // meters
    public int population;
    public int needHelp; // people who cannot evacuate on their own

    public float WaterDepth(float waterLevel) =>
        Mathf.Max(0f, waterLevel - groundHeight);

    public RiskLevel GetRisk(float waterLevel)
    {
        float depth = WaterDepth(waterLevel);
        if (depth >= 1f) return RiskLevel.High;
        if (depth >= 0.3f) return RiskLevel.Medium;
        return RiskLevel.Low;
    }
}
