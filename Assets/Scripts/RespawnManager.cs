using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class RespawnManager : MonoBehaviour
{
    public GameObject player;
    public GameObject respawnLocation;
    public WandUpdater wandUpdaterRef;
    [Header("Scene Settings")]
    [SerializeField] private string levelSceneName; // The gameplay level to reload

    public void Start()
    {
        wandUpdaterRef = GameObject.FindGameObjectWithTag("WandInventoryManager").GetComponent<WandUpdater>();
    }

    private void Update()
    {
        if (wandUpdaterRef == null)
        {
            wandUpdaterRef = GameObject.FindGameObjectWithTag("WandInventoryManager").GetComponent<WandUpdater>();
            if (wandUpdaterRef == null)
            { 
                Debug.Log("No Wand Updater");
                return;
            }
            wandUpdaterRef.LoadWandList(LevelSelectionState.selectedLevelIndex - 1);
        }
    }

    public IEnumerator RespawnObj()
    {
        // Unload the level scene
        AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(levelSceneName);
        while (!unloadOp.isDone)
            yield return null;

        // Load it back additively
        AsyncOperation loadOp = SceneManager.LoadSceneAsync(levelSceneName, LoadSceneMode.Additive);
        while (!loadOp.isDone)
            yield return null;

        // Optional: move player to new scene if needed
        Scene newScene = SceneManager.GetSceneByName(levelSceneName);
        if (newScene.IsValid())
        {
            SceneManager.MoveGameObjectToScene(player, newScene);
            SceneManager.SetActiveScene(newScene);
        }

        // Reinitialize wand updater if needed
        wandUpdaterRef?.LoadWandList(LevelSelectionState.selectedLevelIndex - 1);
    }
}
