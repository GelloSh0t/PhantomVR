using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string sceneName;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entered Trigger: " + other.gameObject.name); // Logs entering object

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player detected! Loading scene: " + sceneName);
            SceneManager.LoadScene(sceneName);
        }
    }
}
