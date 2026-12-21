using System.Collections.Generic;
using System.Linq;
using ByteDance.PICO.XR;
using UnityEngine;

public class FloodSimulator : MonoBehaviour
{
    // Fictional demo data
    [SerializeField] private List<FloodZone> zones = new List<FloodZone>
    {
        new FloodZone { zoneName = "Riverside", groundHeight = 0.2f, population = 1200, needHelp = 2 },
        new FloodZone { zoneName = "La Esperanza", groundHeight = 0.4f, population = 300, needHelp = 25 },
        new FloodZone { zoneName = "Hillside", groundHeight = 2.5f, population = 800, needHelp = 10 }
    };
    [SerializeField] private float riseRate = 0.05f; // meters per second
    [SerializeField] private float maxWaterLevel = 3f;
    [SerializeField] private float reportInterval = 5f;

    private float waterLevel;
    public float WaterLevel => waterLevel;
    private float timer;
    private int highRiskCount;

    private void Update()
    {
        waterLevel = Mathf.Min(maxWaterLevel, waterLevel + riseRate * Time.deltaTime);
        CheckAlerts();

        timer += Time.deltaTime;
        if (timer < reportInterval) return;

        timer = 0f;
        foreach (string line in ResponsePlanner.CreatePlan(zones, waterLevel))
            Debug.Log(line);
    }

    // Vibrate the PICO controllers when another zone reaches high risk
    private void CheckAlerts()
    {
        int current = zones.Count(z => z.GetRisk(waterLevel) == RiskLevel.High);
        if (current > highRiskCount)
        {
            Debug.Log("ALERT: a zone reached high risk");
            if (!Application.isEditor)
                PXR_Input.SendHapticImpulse(PXR_Input.VibrateType.BothController, 0.8f, 500);
        }
        highRiskCount = current;
    }
}
