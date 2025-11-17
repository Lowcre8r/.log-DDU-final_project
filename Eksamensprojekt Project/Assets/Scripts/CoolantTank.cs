using UnityEngine;

public class CoolantTank : MonoBehaviour
{
    [Tooltip("Current coolant level")]
    public float currentLevel = 100f;

    [Tooltip("Time interval between coolant consumption")]
    public float usageInterval = 3f;

    [Tooltip("Amount of coolant consumed per interval")]
    public float amountPerUse = 1f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= usageInterval)
        {
            ConsumeCoolant(amountPerUse);
            timer = 0f;
        }
    }

    public void AddCoolant(float amount)
    {
        currentLevel += amount;
        Debug.Log($"[CoolantTank] Coolant +{amount}, new level = {currentLevel}");
    }

    public void ConsumeCoolant(float amount)
    {
        currentLevel -= amount;
        currentLevel = Mathf.Max(currentLevel, 0f);
        Debug.Log($"[CoolantTank] Coolant -{amount}, new level = {currentLevel}");
    }
}
