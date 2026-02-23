using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance;

    public TextMeshProUGUI timerText; // UI text element to display the timer
    private float elapsedTime = 0f;   // Tracks time in seconds
    private bool isRunning = false;   // Controls whether timer is ticking

    private void Awake()
    {
        // Ensure only one GameTimer exists
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // Destroy duplicates
    }

    // Public getter so other scripts can read elapsed time
    public float ElapsedTime
    {
        get { return elapsedTime; }
    }

    void Update()
    {
        // Update timer if running
        if (isRunning)
        {
            elapsedTime += Time.deltaTime; // Add time since last frame
            UpdateTimerDisplay();          // Refresh text
        }
    }

    // Start the timer only if not already running
    public void StartTimer()
    {
        if (!isRunning)
        {
            isRunning = true;
        }
    }

    // Stop the timer
    public void StopTimer()
    {
        isRunning = false;
    }

    // Update the UI text with formatted time
    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 1000f) % 1000f);

        // Format: 01:23.456
        timerText.text = string.Format("{0:00}:{1:00}.{2:000}", minutes, seconds, milliseconds);
    }

    // Get final time as a formatted string
    public string GetFinalTime()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 1000f) % 1000f);

        return string.Format("{0:00}:{1:00}.{2:000}", minutes, seconds, milliseconds);
    }
}