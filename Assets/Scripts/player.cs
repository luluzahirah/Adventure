using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Animator))]
public class player : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float jumpscale = 8f;
    public bool isground;
    public bool iswall;

    [Header("Scene References")]
    public GameObject soal;
    public GameObject gameOverPanel;
    public GameObject finishPanel;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip jumpSfx;
    public AudioClip gameOverSfx;
    public AudioClip winSfx;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator anim;
    private soalmanager manager;
    private navigation nav;

    private bool touchRight;
    private bool touchLeft;
    private bool kontrolAktif = true;
    private const float WallSlideSpeed = 2f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        manager = FindObjectOfType<soalmanager>();
        nav = FindObjectOfType<navigation>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        if (rb != null)
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        if (!kontrolAktif || soalaktif() != -1)
        {
            HentikanHorizontal();
            SetState(0);
            return;
        }

        float key = 0f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) key -= 1f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) key += 1f;

        if (key > 0f) Gerak(1f);
        else if (key < 0f) Gerak(-1f);
        else if (!touchRight && !touchLeft) HentikanHorizontal();

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) jump();

        UpdateState();
    }

    void FixedUpdate()
    {
        if (rb == null || !kontrolAktif) return;
        if (iswall && !isground && rb.linearVelocity.y < -WallSlideSpeed)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -WallSlideSpeed);
    }

    public void runright()
    {
        if (!BisaGerak()) return;
        touchRight = true;
        touchLeft = false;
        Gerak(1f);
    }

    public void runleft()
    {
        if (!BisaGerak()) return;
        touchLeft = true;
        touchRight = false;
        Gerak(-1f);
    }

    public void stop()
    {
        if (!BisaGerak()) return;
        touchRight = false;
        touchLeft = false;
        HentikanHorizontal();
    }

    public void jump()
    {
        if (!BisaGerak()) return;
        if (rb == null || !isground) return;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpscale);
        isground = false;
        Mainkan(jumpSfx);
    }

    private bool BisaGerak()
    {
        return kontrolAktif && soalaktif() == -1;
    }

    private void Gerak(float arah)
    {
        if (rb == null) return;
        rb.linearVelocity = new Vector2(arah * speed, rb.linearVelocity.y);
        if (sprite != null && Mathf.Abs(arah) > 0.01f)
            sprite.flipX = arah < 0f;
    }

    private void HentikanHorizontal()
    {
        if (rb == null) return;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    private void UpdateState()
    {
        if (anim == null) return;
        int state;
        if (!isground || (rb != null && Mathf.Abs(rb.linearVelocity.y) > 0.1f)) state = 2;
        else if (rb != null && Mathf.Abs(rb.linearVelocity.x) > 0.1f) state = 1;
        else state = 0;
        anim.SetInteger("state", state);
    }

    private void SetState(int state)
    {
        if (anim != null) anim.SetInteger("state", state);
    }

    private void Mainkan(AudioClip clip)
    {
        if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
    }

    public int soalaktif()
    {
        return manager != null ? manager.nomor() : -1;
    }

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj == null) return;

        if (obj.name == "water")
        {
            Transform cam = transform.Find("Camera Utama");
            if (cam == null) cam = transform.Find("Main Camera");
            if (cam != null) cam.parent = null;
            kontrolAktif = false;
            touchRight = false;
            touchLeft = false;
            HentikanHorizontal();
            SetState(0);
            Mainkan(gameOverSfx);
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
            else if (nav != null) nav.TampilkanGameOver();
            return;
        }

        if (obj.CompareTag("pos"))
        {
            BukaSoal(obj.transform.GetSiblingIndex());
            obj.gameObject.SetActive(false);
            return;
        }

        if (obj.CompareTag("Finish"))
        {
            kontrolAktif = false;
            touchRight = false;
            touchLeft = false;
            HentikanHorizontal();
            SetState(0);
            TampilkanHasil();
        }
    }

    private void BukaSoal(int index)
    {
        if (soal == null || index < 0 || index >= soal.transform.childCount) return;
        Transform panel = soal.transform.GetChild(index);
        if (panel != null) panel.gameObject.SetActive(true);
    }

    private void TampilkanHasil()
    {
        Mainkan(winSfx);
        if (finishPanel != null) finishPanel.SetActive(true);
        if (nav != null)
        {
            nav.TampilkanCongratulation();
            return;
        }

        if (finishPanel == null) return;
        int nilai = manager != null ? manager.GetSkor() : 0;
        TMPro.TMP_Text[] texts = finishPanel.GetComponentsInChildren<TMPro.TMP_Text>(true);
        for (int i = 0; i < texts.Length; i++)
        {
            string nama = texts[i].name.ToLowerInvariant();
            if (nama.Contains("nilai")) texts[i].text = "NILAI KAMU: " + nilai;
            else if (nama.Contains("predikat")) texts[i].text = navigation.Predikat(nilai);
        }
    }
}
