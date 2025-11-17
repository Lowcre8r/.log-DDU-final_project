using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BackButtonHandler : MonoBehaviour
{
    private Button backButton;

    void Start()
    {
        backButton = GetComponent<Button>();
        if (backButton != null)
            backButton.onClick.AddListener(LoadStartScene);
    }

    void LoadStartScene()
    {
        SceneManager.LoadScene("StartScene"); // Load the StartScene again
    }
}
