using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControler : MonoBehaviour
{
    public float speed = 7f;
    public float jumpForce = 14f;
    public bool autoRun = true;          // true = běží sám doprava (styl Geometry Dash)
    public float slowFactor = 0.3f;      // rychlost při držení ← / A
    public Transform groundCheck;        // prázdný potomek těsně pod nohama
    public LayerMask groundLayer;        // vrstva "Ground"

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    float h, coyote, jumpBuffer;
    bool grounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f) return;   // pauza / konec hry

        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;

        // --- pohyb do stran ---
        if (autoRun)
        {
            bool slow = keyboard != null && (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed);
            h = slow ? slowFactor : 1f;
        }
        else
        {
            float keyboardMove = keyboard == null ? 0f :
                (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed ? 1f : 0f) -
                (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed ? 1f : 0f);
            float gamepadMove = gamepad == null ? 0f : gamepad.leftStick.x.ReadValue();
            h = Mathf.Abs(keyboardMove) > Mathf.Abs(gamepadMove) ? keyboardMove : gamepadMove;
        }

        bool jumpPressed = keyboard != null && keyboard.spaceKey.wasPressedThisFrame ||
            gamepad != null && gamepad.buttonSouth.wasPressedThisFrame;
        bool jumpReleased = keyboard != null && keyboard.spaceKey.wasReleasedThisFrame ||
            gamepad != null && gamepad.buttonSouth.wasReleasedThisFrame;

        // --- zem pod nohama ---
        grounded = Physics2D.OverlapCircle(groundCheck.position, 0.15f, groundLayer);

        // coyote time: chvilku po opuštění plošiny jde ještě skočit
        coyote = grounded ? 0.1f : coyote - Time.deltaTime;
        // jump buffer: zapamatuje stisk těsně před dopadem
        jumpBuffer = jumpPressed ? 0.1f : jumpBuffer - Time.deltaTime;

        if (jumpBuffer > 0f && coyote > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); // ve starší Unity: rb.velocity
            jumpBuffer = 0f;
            coyote = 0f;
            GameManager.Instance.Play(GameManager.Instance.jumpClip);
        }

        // Předčasné puštění skoku zkrátí výskok.
        if (jumpReleased && rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);

        // otočení postavy
        if (h != 0f && sr != null) sr.flipX = h < 0f;

        // animace
        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(h));
            anim.SetBool("Grounded", grounded);
            anim.SetFloat("VelY", rb.linearVelocity.y);
        }

        // pád do propasti
        if (transform.position.y < -10f) GameManager.Instance.Hit();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(h * speed, rb.linearVelocity.y);
    }

    public void PlayHurt()
    {
        if (anim != null) anim.SetTrigger("Hurt");
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.gameObject.CompareTag("Enemy")) return;

        // skočil nepříteli na hlavu?
        bool stomp = col.GetContact(0).normal.y > 0.5f;
        if (stomp)
        {
            Destroy(col.gameObject);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 0.7f);
            GameManager.Instance.AddScore(50);
            GameManager.Instance.Play(GameManager.Instance.hitClip);
        }
        else GameManager.Instance.Hit();
    }
}
