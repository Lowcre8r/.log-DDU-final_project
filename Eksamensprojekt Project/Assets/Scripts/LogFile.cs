using UnityEngine;

public class LogFile : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player") || other.CompareTag("Drone"))
        {
            Debug.Log("[LogFile] Collected log file. Triggering EndScene...");

            if (SceneFlowManager.Instance != null)
            {
                SceneFlowManager.Instance.LoadEndScene();
            }
            else
            {
                Debug.LogError("SceneFlowManager not found!");
            }

            Destroy(gameObject);
        }
    }
}
