using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 currentRespawnPosition;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Automatically set the starting line as the first respawn point
        currentRespawnPosition = transform.position;
    }

    // --- DEAD ZONES (Physical Collisions) ---
    void OnCollisionEnter(Collision collision)
    {
        // If the player touches Lava (or a DeadZone), respawn them
        if (collision.gameObject.CompareTag("Lava"))
        {
            Respawn();
        }
    }

    // --- CHECKPOINTS (Trigger Overlaps) ---
    void OnTriggerEnter(Collider other)
    {
        // If the player walks into a Checkpoint
        if (other.CompareTag("Checkpoint"))
        {
            // Update the respawn position to the center of the checkpoint
            currentRespawnPosition = other.transform.position;

            Debug.Log("Checkpoint saved at: " + currentRespawnPosition);

            // Optional: Turn off the checkpoint collider so it doesn't trigger again
            other.enabled = false;
        }
    }

    void Respawn()
    {
        // Kill all physics momentum so the player doesn't slide off the respawn point
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Teleport the player back to the last saved position
        transform.position = currentRespawnPosition;
    }
}