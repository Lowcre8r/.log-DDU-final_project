using UnityEngine;
using TMPro;

public class Reservoir : MonoBehaviour
{
    public enum Type { Fuel, Coolant }

    [Header("Tank Settings")]
    public Type type;
    public float currentAmount = 100f;
    public float maxAmount     = 100f;

    [Header("Usage Settings")]
    public bool autoConsume = true;
    public float usageInterval = 2f;     
    public float usageAmount   = 1f;     

    [Header("UI")]
    [Tooltip("Prefab: WorldLabel (Canvas→LabelContainer→TextMeshProUGUI)")]
    public GameObject worldLabelPrefab;
    private TextMeshProUGUI _levelText;

    private float _timer = 0f;

    void Start()
    {
        if (worldLabelPrefab != null)
        {
            var labelGO = Instantiate(worldLabelPrefab, transform);
            labelGO.transform.localPosition = Vector3.up * 1.5f;
            _levelText = FindLabel(labelGO, "TextMeshProUGUI");
            if (_levelText == null)
                Debug.LogError("[Reservoir] Unable to find TMP in WorldLabel instance!");
        }
        else
        {
            Debug.LogError("[Reservoir] worldLabelPrefab not assigned!");
        }
    }

    void Update()
    {
        
        if (_levelText != null)
            _levelText.text = $"{currentAmount:F0}/{maxAmount:F0}";

        
        if (autoConsume && currentAmount > 0f)
        {
            _timer += Time.deltaTime;
            if (_timer >= usageInterval)
            {
                currentAmount = Mathf.Max(0f, currentAmount - usageAmount);
                Debug.Log($"[{type}] Consumed {usageAmount}, remaining = {currentAmount}");
                _timer = 0f;
            }
        }
    }

    
    public void Refill(float amount)
    {
        currentAmount = Mathf.Min(currentAmount + amount, maxAmount);
    }

    private TextMeshProUGUI FindLabel(GameObject root, string childName)
    {
        var tmp = root.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp != null) return tmp;
        var tf = root.transform.Find($"LabelContainer/{childName}");
        return tf != null ? tf.GetComponent<TextMeshProUGUI>() : null;
    }
}
