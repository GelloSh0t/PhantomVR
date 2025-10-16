using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistentPlayer : MonoBehaviour
{
    public string playerTag = "Player";
    private static GameObject instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this.gameObject;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates if already exists
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Look for a spawn point in the new scene
        GameObject spawn = GameObject.FindWithTag("SpawnPoint");
        if (spawn != null)
        {
            transform.position = spawn.transform.position;
            transform.rotation = spawn.transform.rotation;
        }
        else
        {
            Debug.LogWarning("No spawn point found in scene!");
        }
    }
}
