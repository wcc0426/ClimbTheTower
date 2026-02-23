using UnityEngine;
using TMPro;
using System.Collections;

public class LavaRise : MonoBehaviour
{
    [Header("Lava Settings")]
    public float riseSpeed = 1f;    // units per second
    public float startTime = 60f;   // when lava begins (in seconds)

    [Header("UI Warning")]
    public TextMeshProUGUI warningText; // assign in Inspector
    public float warningDuration = 5f;  // how long the text shows

    private bool rising = false;

    void Update()
    {
        if (GameTimer.Instance == null) return;

        // Check if the timer has reached the start time
        if (!rising && GameTimer.Instance.ElapsedTime >= startTime)
        {
            rising = true;
            Debug.Log("Lava is rising!");
        }

        if (rising)
        {
            // Move lava upward every frame
            transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player touched lava! Resetting game...");
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}
