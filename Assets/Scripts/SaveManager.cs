using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public GameObject player;

    private void Start()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
    }   

    public void SavePlayerPosition()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        Vector3 position = player.transform.position;
        PlayerPrefs.SetString("PlayerPosition", JsonUtility.ToJson(position));
        Debug.Log("Player position saved: " + position);
        PlayerPrefs.Save();
    }

    public void LoadPlayerPosition()
    {
        if (PlayerPrefs.HasKey("PlayerPosition"))
        {
            string json = PlayerPrefs.GetString("PlayerPosition");
            Vector3 position = JsonUtility.FromJson<Vector3>(json);
            player.transform.position = position;
            Debug.Log("Player position loaded: " + position);
        }
        else
        {
            Debug.Log("No saved position found.");
        }
    }

    public void DeleteSavedPosition()
    {
        PlayerPrefs.DeleteKey("PlayerPosition");
        Debug.Log("Saved position deleted.");
    }
}