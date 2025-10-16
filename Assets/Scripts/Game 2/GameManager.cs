using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject gameUI;
    public TileManager tileManager;      // << ADD THIS
    public MusicManager musicManager;    // << ADD THIS

    public void StartGame()
{
    Debug.Log("StartGame() triggered");

    // Optional: Hide just the start button or fade it out
    if (gameUI != null)
        gameUI.SetActive(true);

    tileManager.BeginGame();
    musicManager.PlayMusic();
}
}




