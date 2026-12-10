using UnityEngine;

// Odrazová plošina (BoxCollider2D s Is Trigger).
public class JumpPad : MonoBehaviour
{
    public float force = 20f;

    void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D rb = other.attachedRigidbody;
        if (rb != null && other.CompareTag("Player"))
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, force); // ve starší Unity: .velocity
    }
}
