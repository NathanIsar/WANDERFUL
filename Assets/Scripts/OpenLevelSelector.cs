using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class OpenLevelSelector : MonoBehaviour
{
    public string sceneName;
    public LoadSceneMode loadMode;

    void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(sceneName, loadMode);
        }
    }
}
