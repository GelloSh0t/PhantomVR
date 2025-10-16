using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneSpawnManager : MonoBehaviour
{
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(MovePlayerToSpawn());
    }

    IEnumerator MovePlayerToSpawn()
    {
        yield return null; // Wait one frame to ensure everything is loaded

        GameObject spawn = GameObject.FindWithTag("SpawnPoint");
        GameObject xrOrigin = GameObject.FindWithTag("Player"); // Or use a name: GameObject.Find("XR Origin");

        if (spawn != null && xrOrigin != null)
        {
            xrOrigin.transform.position = spawn.transform.position;
            xrOrigin.transform.rotation = spawn.transform.rotation;
            Debug.Log("Moved XR Origin to spawn point.");
        }
        else
        {
            if (spawn == null) Debug.LogWarning("SpawnPoint not found.");
            if (xrOrigin == null) Debug.LogWarning("XR Origin (Player) not found.");
        }
    }
}
