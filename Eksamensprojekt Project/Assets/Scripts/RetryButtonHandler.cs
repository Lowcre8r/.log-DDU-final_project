using UnityEngine;
using UnityEngine.UI;

public class RetryButtonHandler : MonoBehaviour
{
    private Button retryButton;

    void Start()
    {
        retryButton = GetComponent<Button>();
        if (retryButton != null)
            retryButton.onClick.AddListener(OnRetryClicked);
    }

    void OnRetryClicked()
    {
        if (SceneFlowManager.Instance != null)
        {
            SceneFlowManager.Instance.LoadStartScene();
        }
        else
        {
            Debug.LogError("SceneFlowManager not found in scene!");
        }
    }
}
