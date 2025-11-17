using UnityEngine;

public class EnsureAudioListener : MonoBehaviour
{
    void Start()
    {
        if (FindObjectOfType<AudioListener>() == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null && mainCam.GetComponent<AudioListener>() == null)
            {
                mainCam.gameObject.AddComponent<AudioListener>();
                Debug.Log("Audio Listener added to main camera.");
            }
            else
            {
                Debug.LogWarning("No camera found to attach Audio Listener.");
            }
        }
    }
}
