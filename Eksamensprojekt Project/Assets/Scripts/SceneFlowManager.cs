using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFlowManager : MonoBehaviour
{
    public static SceneFlowManager Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Loads the Main gameplay scene
    public void LoadMainScene()
    {
        SceneManager.LoadScene("MainScene");
    }

    // Loads the Disclaimer screen
    public void LoadDisclaimerScene()
    {
        SceneManager.LoadScene("DisclaimerScene");
    }

    // Loads the Death screen
    public void LoadDeathScene()
    {
        SceneManager.LoadScene("DeathScene");
    }

    // Loads the final scene when the game is completed
    public void LoadEndScene()
    {
        SceneManager.LoadScene("EndScene");
    }

    // Goes back to StartScene
    public void LoadStartScene()
    {
        SceneManager.LoadScene("StartScene");
    }

    // Quits the game
    public void QuitGame()
    {
        Debug.Log("[SceneFlowManager] Quitting game...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
