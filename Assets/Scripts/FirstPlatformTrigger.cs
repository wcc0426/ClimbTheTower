using UnityEngine;

public class FirstPlatformTrigger : MonoBehaviour
{
    private bool triggered = false; // Prevents multiple triggers

    [Header("UI References")]
    public GameObject instructionsPanel1; // First instruction text box in UI
    public GameObject instructionsPanel2; // Second instruction text box in UI

    private void OnTriggerEnter(Collider other)
    {
        // Check if the Player touches this platform and it hasn't been triggered before
        if (!triggered && other.CompareTag("Player"))
        {
            triggered = true; // Lock so it doesn't trigger again

            // Start the game timer
            GameTimer.Instance.StartTimer();

            // Hide first instruction panel
            if (instructionsPanel1 != null)
                instructionsPanel1.SetActive(false);

            // Hide second instruction panel
            if (instructionsPanel2 != null)
                instructionsPanel2.SetActive(false);

            Debug.Log("Player touched the first platform! Timer started and instructions hidden.");
        }
    } 
}


