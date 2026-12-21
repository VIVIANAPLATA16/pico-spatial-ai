using UnityEngine;

public class WaterVisual : MonoBehaviour
{
    [SerializeField] private FloodSimulator simulator;
    [SerializeField] private float baseY = -0.05f;

    private void Update()
    {
        if (simulator == null) return;
        Vector3 p = transform.position;
        p.y = baseY + simulator.WaterLevel;
        transform.position = p;
    }
}
