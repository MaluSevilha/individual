using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private Rigidbody2D rb;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;

    public AudioClip collectSound;
    public AudioClip hitSound;
    public float speed;
    public float invincibilityDuration = 1f;
    private bool isInvincible = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (GameController.gameOver)
            return;

        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector2 movement = new Vector2(moveHorizontal, moveVertical);

        rb.MovePosition(rb.position + movement.normalized * Time.fixedDeltaTime * speed);
    }

    private System.Collections.IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;

        float elapsed = 0f;

        while (elapsed < invincibilityDuration)
        {
            // piscar
            spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        spriteRenderer.enabled = true;
        isInvincible = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameController.gameOver)
            return;

        if (other.tag == "Coletavel")
        {
            audioSource.PlayOneShot(collectSound);
            GameController.Collect();   
            Destroy(other.gameObject);
        } else if (other.tag == "Enemy")
        {
            if (!isInvincible)
            {
                if (hitSound != null)
                    audioSource.PlayOneShot(hitSound);
                    
                GameController.TakeHit();
                StartCoroutine(InvincibilityCoroutine());
            }
        }
    }

    
}
