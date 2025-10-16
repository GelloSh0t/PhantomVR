using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnCharacter : MonoBehaviour
{
    public GameObject characterPrefabA;
    public GameObject characterPrefabB;
    public Transform spawnPoint;

    public GameObject continueButton; // Assign your Continue button here

    private GameObject currentSpawned;

    private void Start()
    {
        // Hide the Continue button at start
        if (continueButton != null)
            continueButton.SetActive(false);
    }

    public void SpawnCharacterA()
    {
        Spawn(characterPrefabA);
    }

    public void SpawnCharacterB()
    {
        Spawn(characterPrefabB);
    }

    private void Spawn(GameObject prefab)
    {
        // Destroy the previously spawned character, if any
        if (currentSpawned != null)
        {
            Destroy(currentSpawned);
        }

        // Instantiate the selected character prefab for visual feedback
        currentSpawned = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);

        // Show the Continue button
        if (continueButton != null)
            continueButton.SetActive(true);
    }

    public void LoadNextScene()
    {
        // Just load the next scene — no need to keep character
        SceneManager.LoadScene("MainMenu"); // Replace with your actual scene name
    }
}
