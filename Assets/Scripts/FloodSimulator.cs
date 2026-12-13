using System.Collections.Generic;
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
    private float timer;

    private void Update()
    {
        waterLevel = Mathf.Min(maxWaterLevel, waterLevel + riseRate * Time.deltaTime);
        timer += Time.deltaTime;
        if (timer < reportInterval) return;

        timer = 0f;
        foreach (string line in ResponsePlanner.CreatePlan(zones, waterLevel))
            Debug.Log(line);
    }
}
