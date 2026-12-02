using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

// Na prázdný objekt "GameManager" v každém levelu. Skóre, životy, čas, checkpoint, pauza, konec hry.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    static int totalScore;               // přežije změnu scény

    [Header("Reference")]
    public PlayerControler player;
    public TMP_Text scoreText, livesText, timeText, endText;
    public GameObject endPanel, pausePanel, nextButton;

    [Header("Nastavení levelu")]
    public bool firstLevel = false;      // zaškrtni v Level1 (vynuluje skóre)
    public string nextScene = "";        // prázdné = poslední level
    public float timeLeft = 120f;
    public int maxLives = 5;

    [Header("Zvuky")]
    public AudioClip coinClip, jumpClip, hitClip, winClip;

    AudioSource audioSrc;
    int lives = 3, levelScore;
    float invincibleUntil;
    bool over;
    Vector3 checkpoint;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        audioSrc = gameObject.AddComponent<AudioSource>();
        checkpoint = player.transform.position;
        endPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (firstLevel) totalScore = 0;
        UpdateUI();
    }

    void Update()
    {
        if (over) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) TogglePause();

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            End("ČAS VYPRŠEL", false);
        }
        UpdateUI();
    }

    // ---------- veřejné metody ----------
    public void Play(AudioClip clip)
    {
        if (clip != null && audioSrc != null) audioSrc.PlayOneShot(clip);
    }

    public void AddScore(int points)
    {
        levelScore += points;
        UpdateUI();
    }

    public void AddCoin()
    {
        Play(coinClip);
        AddScore(10);
    }

    public void Heal()
    {
        if (lives < maxLives) lives++;
        Play(coinClip);
        UpdateUI();
    }

    public void SetCheckpoint(Vector3 pos)
    {
        checkpoint = pos + Vector3.up * 0.5f;
    }

    public void Hit()
    {
        if (over || Time.time < invincibleUntil) return;
        invincibleUntil = Time.time + 1f;     // 1 s nezranitelnost
        lives--;
        Play(hitClip);
        player.PlayHurt();

        if (lives <= 0)
        {
            UpdateUI();
            End("PROHRA", false);
            return;
        }

        // návrat na poslední checkpoint
        player.transform.position = checkpoint;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero; // ve starší Unity: .velocity
        UpdateUI();
    }

    public void Win(string ending, int bonus)
    {
        if (over) return;
        Play(winClip);
        AddScore(Mathf.RoundToInt(timeLeft) * 2 + bonus);   // bonus za zbývající čas
        End("VÝHRA!\n" + ending, true);
    }

    // ---------- tlačítka ----------
    public void TogglePause()
    {
        if (pausePanel == null || over) return;
        bool pause = !pausePanel.activeSelf;
        pausePanel.SetActive(pause);
        Time.timeScale = pause ? 0f : 1f;
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextScene);
    }

    // ---------- interní ----------
    void End(string title, bool win)
    {
        over = true;
        if (win) { totalScore += levelScore; levelScore = 0; }
        endText.text = title + "\nSkóre: " + (totalScore + levelScore);
        endPanel.SetActive(true);
        if (nextButton != null) nextButton.SetActive(win && nextScene != "");
        Time.timeScale = 0f;
    }

    void UpdateUI()
    {
        scoreText.text = "Skóre: " + (totalScore + levelScore);
        livesText.text = "Životy: " + lives;
        timeText.text = "Čas: " + Mathf.CeilToInt(timeLeft);
    }
}
