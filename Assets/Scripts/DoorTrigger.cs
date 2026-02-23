using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DoorTrigger : MonoBehaviour
{
    private bool triggered = false; // Prevents multiple triggers at once

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player enters the door trigger and it hasn’t been triggered yet
        if (!triggered && other.CompareTag("Player"))
        {
            triggered = true; // Lock so it doesn't trigger again
            Debug.Log("Player reached the door! Timer stopped.");

            // Stop the game timer
            GameTimer.Instance.StopTimer();

            // Start to reset the scene after 5 seconds
            StartCoroutine(ResetAfterDelay(5f));
        }
    }

    private IEnumerator ResetAfterDelay(float delay)
    {
        // Wait for the delay
        yield return new WaitForSeconds(delay);

        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}