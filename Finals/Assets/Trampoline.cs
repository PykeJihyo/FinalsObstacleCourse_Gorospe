using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [Header("Bounce Settings")]
    [Tooltip("How high the trampoline launches the player.")]
    public float bounceForce = 15f;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the object that touched the trampoline has a Rigidbody (like your player)
        Rigidbody rb = collision.collider.GetComponent<Rigidbody>();

        if (rb != null)
        {
            // 1. Reset the vertical momentum first
            // If we don't do this, falling from a high place will cancel out the bounce force.
            // Resetting it ensures a consistent bounce height every single time.
            Vector3 currentVelocity = rb.linearVelocity;
            currentVelocity.y = 0f;
            rb.linearVelocity = currentVelocity;

            // 2. Apply the upward force instantly
            rb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);

            Debug.Log("Boing! Player launched.");
        }
    }
}