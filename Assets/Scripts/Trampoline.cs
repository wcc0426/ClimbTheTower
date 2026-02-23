using UnityEngine;

public class Trampoline : MonoBehaviour
{
    public float bounceHeight = 6f; // how high the trampoline launches you

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player touched the trampoline
        PlayerMotor motor = other.GetComponent<PlayerMotor>();
        if (motor != null)
        {
            motor.Bounce(bounceHeight);
        }
    }
}
