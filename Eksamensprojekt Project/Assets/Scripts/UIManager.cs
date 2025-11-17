using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI fuelText;
    public TextMeshProUGUI coolantText;
    public TextMeshProUGUI engineTempText;

    [Header("Game Logic References")]
    public Reservoir fuelReservoir;
    public Reservoir coolantReservoir;
    public Engine engine;
    void Update()
    {
        if (fuelReservoir != null)
            fuelText.text = $"Fuel: {fuelReservoir.currentAmount:F0}/{fuelReservoir.maxAmount:F0}";
        if (coolantReservoir != null)
            coolantText.text = $"Coolant: {coolantReservoir.currentAmount:F0}/{coolantReservoir.maxAmount:F0}";
        if (engine != null)
            engineTempText.text = $"Engine Temp: {engine.temperature:F1} °C";
    }
}
