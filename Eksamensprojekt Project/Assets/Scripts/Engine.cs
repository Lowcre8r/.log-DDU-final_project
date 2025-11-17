using System.Collections;
using UnityEngine;
using TMPro;
using Alteruna;
using Alteruna.Trinity;

public class Engine : Synchronizable
{
    [Header("Core Settings")]
    public float temperature = 60f;
    public float heatStep = 2f;
    public float fireThreshold = 120f;
    public GameObject fireParticles;

    [Header("Leak Settings")]
    public PipeGasLeak pipeGasLeak;
    public float leakDelay = 5f;
    private float fireStartTime;
    private bool fireStarted = false;

    [Header("Cooldown Settings")]
    public Reservoir coolantReservoir;
    [Tooltip("0–1 fraction of max to auto-extinguish")]
    public float coolantPercentThreshold = 0.5f;
    public float coolingRate = 0.5f;
    private bool isCooling = false;

    [Header("UI")]
    [Tooltip("Prefab: WorldLabel (Canvas→LabelContainer→TextMeshProUGUI)")]
    public GameObject worldLabelPrefab;
    private TextMeshProUGUI _tempText;

    [Header("Hull")]
    public HullIntegrity hull;

    [Header("Light and Audio")]
    public GameObject lightParent;  // LIGHT PARENT OWNS LIGHTS
    public AudioSource alarmAudioSource;
    public AudioSource engineAudioSource;
    public AudioClip engineSound;
    public AudioClip alarmSound;

    // Network sync
    private bool _oldIsBurning;
    private float _oldTemp;
    public bool IsOnFire => fireStarted;

    private Coroutine blinkingCoroutine;
    private Color originalLightColor;

    void Start()
    {
        InvokeRepeating(nameof(HeatUp), 10f, 10f);

        if (worldLabelPrefab != null)
        {
            var labelGO = Instantiate(worldLabelPrefab, transform);
            labelGO.transform.localPosition = Vector3.up * 2f;
            _tempText = FindLabel(labelGO, "TextMeshProUGUI");
            if (_tempText == null)
                Debug.LogError("[Engine] Unable to find TMP in WorldLabel instance!");
        }
        else
        {
            Debug.LogError("[Engine] worldLabelPrefab not assigned!");
        }

        if (engineAudioSource != null && engineSound != null)
        {
            engineAudioSource.loop = true;
            engineAudioSource.clip = engineSound;
            engineAudioSource.Play();
        }

        //code that remembers the old light color
        var lights = lightParent.GetComponentsInChildren<Light>();
        if (lights.Length > 0)
        {
            originalLightColor = lights[0].color;
        }
    }

    void Update()
    {
        if (_tempText != null)
            _tempText.text = $"Temp: {temperature:F1} °C";

        if (fireStarted && pipeGasLeak != null && !pipeGasLeak.isLeaking &&
            Time.time - fireStartTime >= leakDelay)
        {
            pipeGasLeak.isLeaking = true;
        }

        if (fireStarted &&
            coolantReservoir.currentAmount / coolantReservoir.maxAmount >= coolantPercentThreshold)
        {
            ExtinguishFire();
        }

        if (isCooling)
        {
            temperature -= coolingRate * Time.deltaTime;
            if (temperature <= 80f)
            {
                temperature = 80f;
                isCooling = false;
            }
        }

        if (hull != null)
            hull.isEngineOnFire = fireStarted;

        if (fireStarted != _oldIsBurning || temperature != _oldTemp)
        {
            _oldIsBurning = fireStarted;
            _oldTemp = temperature;
            Commit();
        }
        base.SyncUpdate();
    }

    void HeatUp()
    {
        if (!isCooling && !fireStarted)
        {
            temperature += heatStep;
            if (temperature >= fireThreshold)
                StartFire();
        }
    }

    [SynchronizableMethod]
    public void StartFire()
    {
        if (fireStarted) return;
        fireStarted = true;
        fireStartTime = Time.time;
        if (fireParticles) fireParticles.SetActive(true);

        //red light blink scary
        if (blinkingCoroutine != null)
            StopCoroutine(blinkingCoroutine);
        blinkingCoroutine = StartCoroutine(BlinkRedLight());

        if (alarmAudioSource && alarmSound != null)
        {
            alarmAudioSource.clip = alarmSound;
            alarmAudioSource.Play();
        }
    }

    [SynchronizableMethod]
    public void ExtinguishFire()
    {
        if (!fireStarted) return;
        fireStarted = false;
        isCooling = true;
        if (fireParticles) fireParticles.SetActive(false);

        if (alarmAudioSource)
        {
            alarmAudioSource.Stop();
        }

        if (blinkingCoroutine != null)
        {
            StopCoroutine(blinkingCoroutine);
            blinkingCoroutine = null;
        }

        ResetLightImmediately();
    }

    private IEnumerator BlinkRedLight()
    {
        Light[] lights = lightParent.GetComponentsInChildren<Light>();

        while (fireStarted)
        {
            foreach (var light in lights)
            {
                light.color = Color.red;
            }
            yield return new WaitForSeconds(0.5f);
            foreach (var light in lights)
            {
                light.color = originalLightColor;
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    private void ResetLightImmediately()
    {
        Light[] lights = lightParent.GetComponentsInChildren<Light>();
        foreach (var light in lights)
        {
            light.color = originalLightColor;
        }
    }

    public override void AssembleData(Writer writer, byte LOD)
    {
        writer.Write((byte)(fireStarted ? 1 : 0));
        writer.Write(temperature);
    }

    public override void DisassembleData(Reader reader, byte LOD)
    {
        fireStarted = reader.ReadByte() != 0;
        temperature = reader.ReadFloat();
        _oldIsBurning = fireStarted;
        _oldTemp = temperature;
    }

    private TextMeshProUGUI FindLabel(GameObject root, string childName)
    {
        var tmp = root.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp != null) return tmp;
        var tf = root.transform.Find($"LabelContainer/{childName}");
        return tf != null ? tf.GetComponent<TextMeshProUGUI>() : null;
    }
}
