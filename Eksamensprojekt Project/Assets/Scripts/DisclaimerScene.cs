using UnityEngine;
using UnityEngine.UI;

public class LoadMainFromDisclaimer : MonoBehaviour
{
    private Button continueButton;

    void Start()
    {
        continueButton = GetComponent<Button>();
        if (continueButton != null)
            continueButton.onClick.AddListener(LoadMainScene);
    }

    void LoadMainScene()
    {
        SceneFlowManager flow = FindObjectOfType<SceneFlowManager>();
        if (flow != null)
        {
            flow.LoadMainScene();
        }
        else
        {
            Debug.LogError("SceneFlowManager not found!");
        }
    }
}
