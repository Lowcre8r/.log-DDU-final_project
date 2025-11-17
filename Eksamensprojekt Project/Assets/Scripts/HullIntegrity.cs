using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class HullIntegrity : MonoBehaviour
{
    [Header("Hull Settings")]
    public float maxHP = 100f;
    public float damagePerSecond = 5f;

    [HideInInspector] public bool isEngineOnFire = false;
    [HideInInspector] public bool isPipeLeaking = false;

    private float currentHP;

    [Header("UI Settings")]
    public TextMeshProUGUI hullHPText;

    void Start()
    {
        currentHP = maxHP;
        UpdateHullHPText();
    }

    void Update()
    {
        if ((isEngineOnFire || isPipeLeaking) && currentHP > 0f)
        {
            currentHP -= damagePerSecond * Time.deltaTime;
            currentHP = Mathf.Max(currentHP, 0f);

            Debug.Log($"[HullIntegrity] HP: {currentHP:F1}/{maxHP}");
            UpdateHullHPText();

            if (currentHP <= 0f)
            {
                OnDeath();
            }
        }
    }

    private void UpdateHullHPText()
    {
        if (hullHPText != null)
        {
            hullHPText.text = $"Hull Integrity: {currentHP:F1}/{maxHP}";
        }
    }

    private void OnDeath()
    {
        Debug.Log("[HullIntegrity] Hull destroyed! Loading DeathScene...");

        if (SceneFlowManager.Instance != null)
        {
            SceneFlowManager.Instance.LoadDeathScene();
        }
        else
        {
            Debug.LogError("SceneFlowManager not found! Ensure it's loaded in the StartScene and marked DontDestroyOnLoad.");
        }
    }
}
