\using UnityEngine;

public class EscapeManager : MonoBehaviour
{
    private float escapeHeldTime = 0f; // Tracks how long Escape is held
    private bool quitting = false;     // Prevents multiple quit attempts

    void Update()
    {
        // Check if Escape is being held down
        if (Input.GetKey(KeyCode.Escape))
        {
            // Increase timer based on real time
            escapeHeldTime += Time.unscaledDeltaTime;

            // If held for 3+ seconds then quit game
            if (escapeHeldTime >= 3f && !quitting)
            {
                quitting = true;
                Debug.Log("Escape held for 3 seconds, quitting game...");

#if UNITY_EDITOR
                // Stop play mode if running inside Unity Editor
                UnityEditor.EditorApplication.isPlaying = false;
#else
                // Quit game if in a built application
                Application.Quit();
#endif
            }
        }

        // If Escape key is released
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            if (escapeHeldTime < 3f)
            {
                // Short press (< 3s) then unlock mouse cursor
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Debug.Log("Escape tapped, unlocked mouse.");
            }

            // Reset timer after release
            escapeHeldTime = 0f;
        }
    }
}
