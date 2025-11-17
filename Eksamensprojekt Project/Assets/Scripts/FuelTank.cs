using UnityEngine;

public class FuelTank : MonoBehaviour
{
    [Tooltip("Current fuel level")]
    public float currentLevel = 100f;

    [Tooltip("Time interval between fuel consumption")]
    public float usageInterval = 3f;

    [Tooltip("Amount of fuel consumed per interval")]
    public float amountPerUse = 1f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= usageInterval)
        {
            ConsumeFuel(amountPerUse);
            timer = 0f;
        }
    }

    public void AddFuel(float amount)
    {
        currentLevel += amount;
        Debug.Log($"[FuelTank] Fuel +{amount}, new level = {currentLevel}");
    }

    public void ConsumeFuel(float amount)
    {
        currentLevel -= amount;
        currentLevel = Mathf.Max(currentLevel, 0f);
        Debug.Log($"[FuelTank] Fuel -{amount}, new level = {currentLevel}");
    }
}
