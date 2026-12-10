using UnityEngine;

// Na bodláky, jiskřící kabely apod. (BoxCollider2D s Is Trigger).
public class Hazard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) GameManager.Instance.Hit();
    }
}
