using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public enum ItemType { Fuel, Coolant }
    public ItemType? currentItem = null;

    [Header("Prefabs")]
    public GameObject fuelPrefab;
    public GameObject coolantPrefab;

    [Header("Hand Position")]
    public Transform handPosition;

    [Header("Refill Settings")]
    public float canisterTotalAmount = 30f;   
    public float refillDuration = 3f;        

    private GameObject heldObject;
    private float remainingAmount;            

    // Refill 
    private bool isRefilling = false;
    private float refillStartTime;
    private float transferredAmount = 0f;

    void Update()
    {
        // Drop canister with Backspace
        if (Input.GetKeyDown(KeyCode.Backspace) && heldObject != null)
            DropCanister();

        // Start refilling on E down
        if (Input.GetKeyDown(KeyCode.E) && heldObject != null && currentItem != null)
        {
            isRefilling = true;
            refillStartTime = Time.time;
            transferredAmount = 0f;
        }

        // Perform refill while holding E
        if (Input.GetKey(KeyCode.E) && isRefilling)
            TryRefill();

        // Stop refilling on E up
        if (Input.GetKeyUp(KeyCode.E) && isRefilling)
            isRefilling = false;
    }

    public void PickUpItem(ItemType type)
    {
        if (currentItem != null) return;
        currentItem = type;
        var prefab = (type == ItemType.Fuel) ? fuelPrefab : coolantPrefab;
        if (prefab == null) return;
        heldObject = Instantiate(prefab, handPosition.position, handPosition.rotation, handPosition);
        remainingAmount = canisterTotalAmount;
        Debug.Log($"Picked up {type} canister ({remainingAmount} units).");
    }

    private void TryRefill()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out var hit, 3f)) return;

        var reservoir = hit.collider.GetComponent<Reservoir>();
        if (reservoir == null) return;

        // Only refill matching types
        if ((currentItem == ItemType.Fuel && reservoir.type != Reservoir.Type.Fuel) ||
            (currentItem == ItemType.Coolant && reservoir.type != Reservoir.Type.Coolant))
            return;

        
        float elapsed = Time.time - refillStartTime;
        float targetTransfer = Mathf.Clamp01(elapsed / refillDuration) * canisterTotalAmount;
        float deltaTransfer = targetTransfer - transferredAmount;
        if (deltaTransfer <= 0f) return;

        float spaceLeft = reservoir.maxAmount - reservoir.currentAmount;
        float actualTransfer = Mathf.Min(deltaTransfer, remainingAmount, spaceLeft);

        reservoir.Refill(actualTransfer);
        remainingAmount -= actualTransfer;
        transferredAmount += actualTransfer;

        Debug.Log($"Transferred {actualTransfer:F2}. Reservoir: {reservoir.currentAmount:F1}/{reservoir.maxAmount}. Canister left: {remainingAmount:F1}");

        if (remainingAmount <= 0f || reservoir.currentAmount >= reservoir.maxAmount)
        {
            isRefilling = false;
            DropCanister();
        }
    }

    private void DropCanister()
    {
        Destroy(heldObject);
        heldObject = null;
        currentItem = null;
        Debug.Log("Canister empty or dropped.");
    }
}
