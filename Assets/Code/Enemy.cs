using UnityEngine;

// Na nepřítele (Rigidbody2D = Kinematic, BoxCollider2D, tag "Enemy"). Chodí tam a zpět.
public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 3f;

    float startX, lastX;
    Rigidbody2D rb;
    SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        startX = transform.position.x;
        lastX = startX;
    }

    void FixedUpdate()
    {
        float x = startX + Mathf.PingPong(Time.time * speed, distance);
        rb.MovePosition(new Vector2(x, rb.position.y));
        if (sr != null && x != lastX) sr.flipX = x < lastX;
        lastX = x;
    }
}
