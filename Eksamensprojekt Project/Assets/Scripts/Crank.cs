using UnityEngine;

public class Crank : MonoBehaviour
{
    public PipeGasLeak pipeGasLeak;
    public Engine engine;
    public float holdDuration = 5f;  // HOLD E 5 SECONDS
    private float holdTimer = 0f;
    private bool inZone = false;
    private int step = 0;            // 0 SHUT, 1 OPEN

    void Update()
    {
        if (!inZone || pipeGasLeak == null || engine == null)
            return;

        if (Input.GetKey(KeyCode.E))
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdDuration)
            {
                if (step == 0 && pipeGasLeak.isLeaking)
                {
                    pipeGasLeak.isLeaking = false;
                    step = 1;
                }
                else if (step == 1 && !pipeGasLeak.isLeaking && !engine.IsOnFire)
                {
                    pipeGasLeak.isLeaking = true;
                    step = 2;
                }
                holdTimer = 0f;
            }
        }
        else if (holdTimer > 0f)
        {
            holdTimer = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerInventory>() != null)
        {
            inZone = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerInventory>() != null)
        {
            inZone = false;
            holdTimer = 0f;
        }
    }
}
