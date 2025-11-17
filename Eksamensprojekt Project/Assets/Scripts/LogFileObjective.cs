using UnityEngine;

public class LogFileObjective : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("UboatDrone")) 
        {
            Debug.Log("[LogFileObjective] Objective collected by UboatDrone. Loading EndScene...");

            if (SceneFlowManager.Instance != null)
            {
                SceneFlowManager.Instance.LoadEndScene();
            }
            else
            {
                Debug.LogError("SceneFlowManager.Instance is null. Make sure it was loaded in StartScene and marked DontDestroyOnLoad.");
            }

            Destroy(gameObject); 
        }
    }
}
