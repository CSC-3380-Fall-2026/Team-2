using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class ExplodingEnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;
    public float detectionRange = 10f;

    [Header("Explosion Settings")]
    public float triggerRange = 2f;
    public float explosionRadius = 3f;
    public int explosionDamage = 3;
    public float warningTime = 1.2f;
    public GameObject explosionPrefab; // for effects
    [Header("Sound Effects")]
    public AudioClip explosionSound;

    private Rigidbody2D rb;
    private Transform player;
    private SpriteRenderer sprite;
    private Color originalColor;

    private bool isExploding = false;
    private float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

        if (sprite != null)
            originalColor = sprite.color;
    }

    void FixedUpdate()
    {
        if (isExploding)
        {
            rb.linearVelocity = Vector2.zero;

            if (sprite != null)
            {
                sprite.color =
                    Mathf.PingPong(Time.time * 15f, 1f) > 0.5f
                    ? Color.red : originalColor;
            }

            timer -= Time.fixedDeltaTime;

            if (timer <= 0)
                Explode();

            return;
        }

        if (player == null)
        {
            GameObject target =
                GameObject.FindGameObjectWithTag("Player");

            if (target != null)
                player = target.transform;
        }

        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float distance = Vector2.Distance(
            transform.position, player.position);

        if (distance <= triggerRange)
        {
            isExploding = true;
            timer = warningTime;
            rb.linearVelocity = Vector2.zero;
        }
        else if (distance <= detectionRange)
        {
            Vector2 direction =
                (player.position - transform.position).normalized;

            rb.linearVelocity = direction * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void Explode()
    {
        if (player != null)
        {
            float distance = Vector2.Distance(
                transform.position, player.position);

            if (distance <= explosionRadius)
            {
                PlayerHealth health =
                    player.GetComponent<PlayerHealth>();

                if (health != null)
                    health.TakeDamage(explosionDamage);
            }
        }

        Debug.Log("Enemy exploded!");
        if (explosionSound != null)
        {
            audioHandler.Instance?.playSfx(explosionSound);
        }
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, explosionPrefab.transform.rotation); // for particle and presave rotation
        }
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}