using UnityEngine;

public class OutOfBoundsRespawn : MonoBehaviour
{
    [Tooltip("The Y-coordinate threshold that triggers a teleport.")]
    public float fallThreshold = -10f;

    [Tooltip("The destination coordinates.")]
    public Vector3 respawnPosition = Vector3.zero; // (0, 0, 0)

    void Update()
    {
        if (transform.position.y < fallThreshold)
        {
            Teleport();
        }
    }

    void Teleport()
    {
        // Reset velocity if using a Rigidbody so the object doesn't keep falling fast
        if (TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.linearVelocity = Vector3.zero; // Use rb.velocity in Unity 2022 or older
            rb.angularVelocity = Vector3.zero;
        }

        // Disable CharacterController briefly if present, otherwise it overrides transform.position
        if (TryGetComponent<CharacterController>(out CharacterController cc))
        {
            cc.enabled = false;
            transform.position = respawnPosition;
            cc.enabled = true;
        }
        else
        {
            transform.position = respawnPosition;
        }
    }
}
