using UnityEngine;

// Na vlajku (BoxCollider2D s Is Trigger). Po dotyku se uloží pozice a vlajka změní barvu.
public class Checkpoint : MonoBehaviour
{
    public Color activeColor = Color.cyan;
    bool used;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;
        GameManager.Instance.SetCheckpoint(transform.position);

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.color = activeColor;
    }
}
