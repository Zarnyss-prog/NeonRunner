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
    public bool waitForStart = true;     // stojí, dokud hráč nezačne (skok / D / →)

    [Header("Otáčení kostky")]
    public float spinSpeed = 120f;       // stupňů za sekundu ve vzduchu (menší = pomalejší)
    public float snapSpeed = 600f;       // jak rychle se po dopadu srovná na 90°

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    Transform visual;
    float visualAngle;
    float h, coyote, jumpBuffer;
    bool grounded;
    bool started;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();

        // pojistka: když není přiřazený groundCheck, vytvoří se sám
        if (groundCheck == null)
        {
            GameObject gc = new GameObject("GroundCheck");
            gc.transform.SetParent(transform);
            gc.transform.localPosition = new Vector3(0, -0.5f, 0);
            groundCheck = gc.transform;
        }

        SetupVisual();
    }

    // Obrázek postavy přesune na potomka, aby se točil jen obrázek, ne hitbox.
    void SetupVisual()
    {
        if (sr == null) return;

        if (sr.gameObject == gameObject)
        {
            GameObject v = new GameObject("Visual");
            v.transform.SetParent(transform, false);

            SpriteRenderer n = v.AddComponent<SpriteRenderer>();
            n.sprite = sr.sprite;
            n.color = sr.color;
            n.sharedMaterial = sr.sharedMaterial;
            n.sortingLayerID = sr.sortingLayerID;
            n.sortingOrder = sr.sortingOrder;
            n.flipX = sr.flipX;
            n.flipY = sr.flipY;

            sr.enabled = false;
            sr = n;
        }

        visual = sr.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f) return;   // pauza / konec hry

        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;

        // --- čekání na start ---
        if (waitForStart && !started)
        {
            bool startKey =
                (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame ||
                                      keyboard.dKey.wasPressedThisFrame ||
                                      keyboard.rightArrowKey.wasPressedThisFrame)) ||
                (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame);
            if (startKey) started = true;
        }

        // --- pohyb do stran ---
        if (autoRun)
        {
            if (waitForStart && !started)
            {
                h = 0f;   // čeká na start
            }
            else
            {
                bool slow = keyboard != null && (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed);
                h = slow ? slowFactor : 1f;
            }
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
            if (GameManager.Instance != null)
                GameManager.Instance.Play(GameManager.Instance.jumpClip);
        }

        // Předčasné puštění skoku zkrátí výskok.
        if (jumpReleased && rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);

        // --- otáčení kostky ---
        if (visual != null)
        {
            if (grounded)
            {
                // na zemi se srovná na nejbližších 90°
                float target = Mathf.Round(visualAngle / 90f) * 90f;
                visualAngle = Mathf.MoveTowards(visualAngle, target, snapSpeed * Time.deltaTime);
            }
            else
            {
                // ve vzduchu se točí stálou rychlostí (po směru hodinových ručiček)
                visualAngle -= spinSpeed * Time.deltaTime;
            }
            visual.localRotation = Quaternion.Euler(0f, 0f, visualAngle);
        }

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
        if (transform.position.y < -10f && GameManager.Instance != null)
            GameManager.Instance.Hit();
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