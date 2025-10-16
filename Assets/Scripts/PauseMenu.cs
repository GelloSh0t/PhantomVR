using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public GameObject wristUI;
    public TextMeshProUGUI TimerText;
    public GameObject rateUIPanel;
    public GameObject rateUIContent;
    public TextMeshProUGUI ratingValueText;
    public TextMeshProUGUI ratePromptText;
    public Slider painSlider;
    public TextMeshProUGUI thankYouText;
    public bool activeWristUI = true;
    private float elapsedTime = 0f;
    private bool isTimerRunning = false;
    private bool wasWristUIActiveBeforeRating = false;

    void Start()
    {
        isTimerRunning = true;
        DisplayWristUI();
        rateUIPanel.SetActive(false);
        thankYouText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isTimerRunning)
        {
            elapsedTime += Time.unscaledDeltaTime;
            UpdateTimerUI();
        }
    }

    public void PauseButtonPressed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            DisplayWristUI();
        }
    }

    public void DisplayWristUI()
    {
        if (activeWristUI)
        {
            wristUI.SetActive(false);
            activeWristUI = false;
            Time.timeScale = 1;
            isTimerRunning = true;
        }
        else
        {
            wristUI.SetActive(true);
            activeWristUI = true;
            Time.timeScale = 0;
            isTimerRunning = false;
        }
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        TimerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void RestartGame()
{
    Time.timeScale = 1;
    StartCoroutine(RestartAfterFrame());
}

IEnumerator RestartAfterFrame()
{
    yield return null; // wait one frame
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    elapsedTime = 0f;
    UpdateTimerUI();
}

    public void ReturnToHub()
    {
        elapsedTime = 0f;
        UpdateTimerUI();
        SceneManager.LoadScene("Starterhub");
    }

    public float GetElapsedTime()
    {
        return elapsedTime;
    }

    public void OpenRateUI()
    {
        // Store whether wrist UI was active before opening the rating UI
        wasWristUIActiveBeforeRating = wristUI.activeSelf;
        
        // Hide the wrist UI
        wristUI.SetActive(false);
        activeWristUI = false;
        
        // Open the rate UI
        rateUIPanel.SetActive(true);
        rateUIContent.SetActive(true);
        thankYouText.gameObject.SetActive(false);
        painSlider.value = 0;
        UpdateRatingValue();
    }

    public void CloseRateUI()
    {
        rateUIPanel.SetActive(false);

        if (wasWristUIActiveBeforeRating)
        {
            wristUI.SetActive(true);
            activeWristUI = true;
            Time.timeScale = 0;
            isTimerRunning = false;
        }
    }

    public void UpdateRatingValue()
    {
        ratingValueText.text = painSlider.value.ToString("0");
    }

    public void SubmitRating()
    {
        rateUIContent.SetActive(false);
        thankYouText.gameObject.SetActive(true);
        StartCoroutine(CloseRatingAfterDelay(2f));
    }

    IEnumerator CloseRatingAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        CloseRateUI();
    }
}
