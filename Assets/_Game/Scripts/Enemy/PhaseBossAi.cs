
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class PhaseBossAI : MonoBehaviour
{
    [Header("Movement")]
    public float detectionRange = 15f;
    public float attackRange = 2f;

    [Header("Phase 1")]
    public float phase1Speed = 2f;
    public int phase1Damage = 1;

    [Header("Phase 2")]
    public float phase2Speed = 3.5f;
    public int phase2Damage = 2;

    [Header("Phase 3")]
    public float phase3Speed = 5f;
    public int phase3Damage = 3;

    [Header("Projectiles")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float shootingRange = 10f;
    public float phase2ShootDelay = 2f;
    public float phase3ShootDelay = 0.8f;

    [Header("Charge Settings")]
    public float chargeSpeed = 14f;
    public float chargeDuration = 0.4f;
    public float chargeCooldown = 4f;

    [Header("Audio Settings")]
    public AudioClip bossMusic;
    public AudioClip explorationMusic;
    public AudioClip projectileSound;

    private bool bossMusicPlaying = false;

    private Rigidbody2D rb;
    private EnemyHealth enemyHealth;
    private SpriteRenderer sprite;
    private Transform player;

    private float nextAttack;
    private float nextShot;
    private float nextCharge;
    private float chargeTimer;
    private Vector2 chargeDirection;

    [SerializeField] private int currentPhase = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (enemyHealth.CurrentHealth <= 0)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        UpdatePhase();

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

        Vector2 direction =
            (player.position - transform.position).normalized;

        if (chargeTimer > 0 && currentPhase == 3)
        {
            rb.linearVelocity = chargeDirection * chargeSpeed;
            chargeTimer -= Time.fixedDeltaTime;

            if (distance <= attackRange)
                AttackPlayer(phase3Damage);
            return;
        }

        if (distance > detectionRange)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        if (!bossMusicPlaying && bossMusic != null)
        {
            audioHandler.Instance?.playMusic(bossMusic);
            bossMusicPlaying = true;
        }

        float speed = phase1Speed;
        int damage = phase1Damage;

        if (currentPhase == 2)
        {
            speed = phase2Speed;
            damage = phase2Damage;
        }
        else if (currentPhase == 3)
        {
            speed = phase3Speed;
            damage = phase3Damage;
        }

        if (distance > attackRange)
        {
            rb.linearVelocity = direction * speed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            AttackPlayer(damage);
        }

        // Projectile attacks during phases 2 and 3
        if (currentPhase >= 2 &&
            distance <= shootingRange &&
            Time.time >= nextShot)
        {
            Shoot();

            nextShot = Time.time +
                (currentPhase == 2
                ? phase2ShootDelay
                : phase3ShootDelay);
        }

        // Charge attack during phase 3
        if (currentPhase == 3 &&
            distance > attackRange &&
            Time.time >= nextCharge)
        {
            chargeDirection = direction;
            chargeTimer = chargeDuration;
            nextCharge = Time.time + chargeCooldown;
        }
    }

    void UpdatePhase()
    {
        float healthPercent =
            (float)enemyHealth.CurrentHealth /
            enemyHealth.maxHealth;

        int newPhase = 1;

        if (healthPercent <= 1f / 3f)
            newPhase = 3;
        else if (healthPercent <= 2f / 3f)
            newPhase = 2;

        if (newPhase == currentPhase)
            return;

        currentPhase = newPhase;
        chargeTimer = 0f;

        Debug.Log("Boss entered phase " + currentPhase);

        if (sprite != null)
        {
            if (currentPhase == 1)
                sprite.color = new Color(0.5f, 0f, 0f);
            else if (currentPhase == 2)
                sprite.color = new Color(1f, 0.5f, 0f);
            else
                sprite.color = Color.red;
        }
    }

    void AttackPlayer(int damage)
    {
        if (Time.time < nextAttack)
            return;

        PlayerHealth health =
            player.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage);
            nextAttack = Time.time + 1.5f;
        }
    }

    void Shoot()
    {
        if (projectilePrefab == null)
            return;

        Vector3 spawnPosition = firePoint != null
            ? firePoint.position
            : transform.position;

        Vector2 direction =
            (player.position - spawnPosition).normalized;

        GameObject bullet = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity);

        EnemyProjectile projectile =
            bullet.GetComponent<EnemyProjectile>();

        if (projectile != null)
            projectile.SetDirection(direction);
        if (projectileSound != null)
        {
            audioHandler.Instance?.playSfx(projectileSound);
        }
    }
    void OnDisable()
    {
        if (bossMusicPlaying)
        {
            if (explorationMusic != null)
            {
                audioHandler.Instance?.playMusic(explorationMusic);
            }

            bossMusicPlaying = false;
        }
    }
}
