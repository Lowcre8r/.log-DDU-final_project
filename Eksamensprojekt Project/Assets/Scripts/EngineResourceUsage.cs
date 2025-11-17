using UnityEngine;

public class EngineResourceUsage : MonoBehaviour
{
    [SerializeField] private FuelTank fuelTank;
    [SerializeField] private CoolantTank coolantTank;

    [SerializeField] private float usageInterval = 3f;
    [SerializeField] private float amountPerUse = 1f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= usageInterval)
        {
            fuelTank.ConsumeFuel(amountPerUse);
            coolantTank.ConsumeCoolant(amountPerUse);
            timer = 0f;
        }
    }
}
