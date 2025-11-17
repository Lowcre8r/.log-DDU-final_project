using UnityEngine;

public class MenuToggle : MonoBehaviour
{
    public GameObject serverMenu;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            serverMenu.SetActive(!serverMenu.activeSelf);
        }
    }
}
