using UnityEngine;
using System.Collections;

public class DisappearingPlatform : MonoBehaviour
{
    public float disappearDelay = 2f;   // Time before the platform disappears after being triggered
    public float reappearDelay  = 3f;   // Time the platform stays hidden before coming back

    private bool isRunning;             // Prevents overlapping coroutines
    private Collider[] colliders;       // Stores all colliders on this platform
    private Renderer[] renderers;       // Stores all renderers on this platform

    void Awake()
    {
        // Get all colliders and renderers from this object
        colliders  = GetComponentsInChildren<Collider>(includeInactive: true);
        renderers  = GetComponentsInChildren<Renderer>(includeInactive: true);
    }

    public void Trigger()
    {
        // Start the disappear/reappear cycle if not running
        if (!isRunning) StartCoroutine(Cycle());
    }

    private IEnumerator Cycle()
    {
        isRunning = true; // Lock so no overlap

        // Wait before disappearing
        yield return new WaitForSeconds(disappearDelay);

        // Disable colliders (no standing on it) and hide visuals
        foreach (var c in colliders)  c.enabled = false;
        foreach (var r in renderers)  r.enabled = false;

        // Stay hidden for the reappear delay
        yield return new WaitForSeconds(reappearDelay);

        // Reenable colliders and visuals
        foreach (var c in colliders)  c.enabled = true;
        foreach (var r in renderers)  r.enabled = true;

        isRunning = false; // Unlock so it can be triggered again
    }
}
