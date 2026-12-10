using UnityEngine;

// Tajná zeď (BoxCollider2D s Is Trigger). Po vstupu hráče plynule zprůhlední.
public class SecretWall : MonoBehaviour
{
    SpriteRenderer sr;
    bool revealed;

    void Start() { sr = GetComponentInChildren<SpriteRenderer>(); }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) revealed = true;
    }

    void Update()
    {
        if (!revealed || sr == null) return;
        Color c = sr.color;
        c.a = Mathf.MoveTowards(c.a, 0f, Time.deltaTime * 2f);
        sr.color = c;
    }
}
