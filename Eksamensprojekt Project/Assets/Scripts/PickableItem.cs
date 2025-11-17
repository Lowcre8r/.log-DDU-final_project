using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PickableItem : MonoBehaviour
{
    public PlayerInventory.ItemType itemType;
    public float cooldownTime = 20f; // COOLDOWN
    private float lastCollectedTime = -Mathf.Infinity;
    private void OnMouseDown()
    {
        var inv = FindObjectOfType<PlayerInventory>();
        if (inv == null) return;

        // logic check to see if cooldown is over : D
        if (Time.time - lastCollectedTime >= cooldownTime)
        {
            if (inv.currentItem == null)
            {
                inv.PickUpItem(itemType);
                lastCollectedTime = Time.time; 
                Debug.Log($"[PickableItem] Picked up {itemType}");
            }
            else
            {
                Debug.Log("[PickableItem] Already holding something.");
            }
        }
        else
        {
            float remainingTime = cooldownTime - (Time.time - lastCollectedTime);
            Debug.Log($"[PickableItem] Cooldown active. Try again in {remainingTime:F1} seconds.");
        }
    }
}
