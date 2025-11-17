using UnityEngine;

public class RefillStation : MonoBehaviour
{
    [Tooltip("Which Reservoir to refill")]
    public Reservoir targetReservoir;
    [Tooltip("Units per second to refill")]
    public float refillRate = 10f;

    private bool playerInZone = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerInventory>() != null)
            playerInZone = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerInventory>() != null)
            playerInZone = false;
    }

    void Update()
    {
        if (playerInZone && targetReservoir != null && Input.GetKey(KeyCode.E))
        {
            targetReservoir.Refill(refillRate * Time.deltaTime);
        }
    }
}
