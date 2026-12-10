using UnityEngine;

// Na mince a srdíčka (CircleCollider2D s Is Trigger). Typ vyber v inspektoru.
public class Pickup : MonoBehaviour
{
    public enum Type { Coin, Heart }
    public Type type;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (type == Type.Heart) GameManager.Instance.Heal();
        else GameManager.Instance.AddCoin();

        Destroy(gameObject);
    }
}
