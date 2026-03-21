using EZCameraShake;
using TMPro;
using UnityEngine;


public class PlayerMovement : MonoBehaviour
{
    [Header("Player Stats")]
    public int speed = 5;
    public int jumpForce = 10;
    public float health = 20f;
    public int bulletCount = 0;
    public int fruit = 0;

    [Header("Layers")]
    public LayerMask GroundLayer;

    [Header("Game Objects")]
    public GameObject bulletPrefab;
    public GameObject bulletSpawn;
    public GameObject shadow;
    public Transform groundCheck;

    [Header("UI")]
    public HealthBar healthBar;
    public RockBar rockBar;
    public TextMeshProUGUI fruitCountUI;
    public UIManager uiManager;

    [Header("Audio")]
    public AudioSource walking;
    public AudioSource jumping;
    public AudioClip shootSound;
    public AudioClip deadSound;
    public AudioClip jumpSound;
    public AudioClip healSound;
    public AudioClip fruitSound;
    public AudioClip rottenAppleSound;

    [Header("Particles")]
    public ParticleSystem shootEffect;
    public ParticleSystem heal;
    public ParticleSystem dead;

    [Header("Sprite Change")]
    public Sprite[] sprite = new Sprite[5];
    public Sprite[] spriteJump = new Sprite[5];

    public NormalShoot NormalShoot;
    public BowShooting BowShooting;

    public bool normalShooting = true;

    private Rigidbody2D rb;
    private bool jump = false;
    private bool isMoving = false;
    private float bound = 7.5f;
    private float scale;
    private SpriteRenderer sr;

    // Mobile input
    private int mobileDirection = 0; // -1 left, 1 right, 0 none

    void Start()
    {
        NormalShoot = GetComponent<NormalShoot>();
        BowShooting = GetComponent<BowShooting>();
        PlayerPrefs.SetInt("Score", 0);
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        scale = transform.localScale.x;
        InvokeRepeating(nameof(healthDrain), 10f, 5f);
        healthBar.SetMaxHealth(health);
        rockBar.SetMaxRock(10);
        fruitCountUI.text = "00";
        bulletCount = 2;
    }

    void Update()
    {
        if (isGrounded())
        {
            shadow.SetActive(true);
        } else
        {
            shadow.SetActive(false);
        }

        if(sr.sprite == spriteJump[0] || sr.sprite == spriteJump[1] || sr.sprite == spriteJump[2] || sr.sprite == spriteJump[3] || sr.sprite == spriteJump[4])
        {
            jumping.enabled = true;
        } else
        {
            jumping.enabled = false;
        }

        fruitCountUI.text = fruit.ToString("D2");

        healthBar.SetHealth(health);
        rockBar.SetRock(bulletCount);

        spriteChange(fruit);

        // Keyboard input
        float keyboardDirection = Input.GetAxis("Horizontal");

        // Combine mobile and keyboard input (mobile overrides if active)
        float finalDirection = mobileDirection != 0 ? mobileDirection : keyboardDirection;

        // Movement
        rb.linearVelocity = new Vector2(finalDirection * speed, rb.linearVelocity.y);

        isMoving = Mathf.Abs(finalDirection) > 0.01f;

        if (isMoving && isGrounded())
        {
            walking.enabled = true;
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                new Vector3(transform.localScale.x, 0.04f, transform.localScale.z),
                Time.deltaTime * 5f
            );
        } else
        {  walking.enabled = false;
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                new Vector3(transform.localScale.x, 0.05f, transform.localScale.z),
                Time.deltaTime * 10f
            );
        }

        // Jump (keyboard)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded())
        {
            AudioSource.PlayClipAtPoint(jumpSound, transform.position, 1f);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jump = true;
        }

        if (Input.GetKeyUp(KeyCode.Space) && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            jump = false;
        }
        if (normalShooting)
        {
            if (Input.GetMouseButtonDown(1) && bulletCount > 0)
            {
                shoot();
            }
        }
        else
        { 
            
        }

        if (health <= 0f)
        {
            bulletCount = 0;
            CameraShaker.Instance.ShakeOnce(2f, 2f, 0.1f, 0.2f);
            uiManager.GameOver();
            AudioSource.PlayClipAtPoint(deadSound, transform.position, 1f);
            Instantiate(dead, transform.position, Quaternion.identity);
            gameObject.SetActive(false);
        }

        if (gameObject.transform.position.x >= bound)
        {
            Vector3 pos = gameObject.transform.position;
            pos.x = bound;
            gameObject.transform.position = pos;
        }

        if (gameObject.transform.position.x <= -bound)
        {
            Vector3 pos = gameObject.transform.position;
            pos.x = -bound;
            gameObject.transform.position = pos;
        }
    }

    private void healthDrain()
    {
        health -= 1f;
    }

    private bool isGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, GroundLayer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            AudioSource.PlayClipAtPoint(shootSound, transform.position, 1f);
            bulletCount++;
            if (bulletCount > 10) bulletCount = 10;
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Fruit"))
        {
            if (fruit + 1 > PlayerPrefs.GetInt("HighScore"))
            {
                PlayerPrefs.SetInt("HighScore", fruit + 1);
            }

            PlayerPrefs.SetInt("Score", fruit + 1);

            AudioSource.PlayClipAtPoint(fruitSound, transform.position, 1f);
            Instantiate(heal, transform.position, Quaternion.identity);
            fruit++;
            health += 2f;
            if (health > 20f) health = 20f;
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Bomb"))
        {
            health -= 5f;
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("HealthPack"))
        {
            AudioSource.PlayClipAtPoint(healSound, transform.position, 1f);
            Instantiate(heal, transform.position, Quaternion.identity);
            health += 10f;
            if (health > 20f) health = 20f;
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("BadFruit"))
        {
            CameraShaker.Instance.ShakeOnce(1f, 1f, 0.1f, 0.1f);
            AudioSource.PlayClipAtPoint(rottenAppleSound, transform.position, 1f);
            health -= 3f;
            Destroy(collision.gameObject);
        }
    }

    private void shoot()
    {
        if(normalShooting)
            NormalShoot.Shoot();
        else
            BowShooting.Shoot();
    }

    private void spriteChange(int fruit)
    {
        if (jump && !isGrounded())
        {
            if (fruit == 0) sr.sprite = spriteJump[0];
            else if (fruit == 1) sr.sprite = spriteJump[1];
            else if (fruit == 2) sr.sprite = spriteJump[2];
            else if (fruit == 3) sr.sprite = spriteJump[3];
            else if (fruit >= 4) sr.sprite = spriteJump[4];
        }
        else
        {
            if (fruit == 0) sr.sprite = sprite[0];
            else if (fruit == 1) sr.sprite = sprite[1];
            else if (fruit == 2) sr.sprite = sprite[2];
            else if (fruit == 3) sr.sprite = sprite[3];
            else if (fruit >= 4) sr.sprite = sprite[4];
        }
    }

    /* ================= MOBILE INPUT METHODS ================= */
    public void MoveLeft() => mobileDirection = -1;
    public void MoveRight() => mobileDirection = 1;
    public void StopMoving() => mobileDirection = 0;

    public void MobileJump()
    {
        if (isGrounded() && rb.linearVelocity.y <= 0.01f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jump = true;
        }
    }

    public void MobileShoot()
    {
        if (bulletCount > 0)
        {
            bulletCount--;
            shoot();
        }
    }

}
