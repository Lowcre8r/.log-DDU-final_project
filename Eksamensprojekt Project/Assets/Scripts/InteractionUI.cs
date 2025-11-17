using UnityEngine;
using TMPro;

public class InteractionUI : MonoBehaviour
{
    public Camera playerCamera;  

    private TextMeshProUGUI interactionText; 

    private void Start()
    {
        
        if (playerCamera == null)
        {
            playerCamera = Camera.main;  
        }
        interactionText = GetComponent<TextMeshProUGUI>();
        if (interactionText == null)
        {
            Debug.LogError("[InteractionUI] TextMeshProUGUI component is missing.");
        }
    }

    private void Update()
    {
        if (playerCamera != null && interactionText != null)
        {
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Fuel"))
                {
                    interactionText.text = "Click on fuel canister to pickup";
                }
                else if (hit.collider.CompareTag("Coolant"))
                {
                    interactionText.text = "Click on coolant canister to pickup";
                }
                else if (hit.collider.CompareTag("FuelRefill"))
                {
                    interactionText.text = "Hold E to refill fuel";
                }
                else if (hit.collider.CompareTag("CoolantRefill"))
                {
                    interactionText.text = "Hold E to refill coolant";
                }
                else if (hit.collider.CompareTag("Pipe"))
                {
                    interactionText.text = "Hold E to fix pipes";
                }
                else
                {
                    interactionText.text = "";
                }
            }
        }
    }
}
