
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]


[RequireComponent(typeof(EnemyHealth))]
public class RangedEnemyAI : MonoBehaviour
{
    public float moveSpeed = 2.5f;



    public float detectionRange = 8f;
    public float shootingRange = 5f;
    public float stopDistance = 3f;

    public float attackCooldown = 1.5f;

    public GameObject projectilePrefab;
    public Transform firePoint;
    public LayerMask wallLayers;

    public AudioClip projectileSound; //adds projectile sound

    private Rigidbody2D rb;
    private Transform player;
    private Vector2 moveDirection;
    private float nextAttackTime;
    private Vector2 direction;

    [SerializeField] private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    //Clears movement after repositioning and clears the attack cooldown on revival.
    internal void ResetRoomMovement(bool revived) {
        moveDirection = Vector2.zero;
        if (revived) {
            nextAttackTime = 0f;
        }
    }

    void Update()
    {
        if (player == null)
        {
            GameObject target = GameObject.FindGameObjectWithTag("Player");

            if (target != null) player = target.transform;
        }

        moveDirection = Vector2.zero;

        if (player == null)
            return;

        float distance = Vector2.Distance( transform.position, player.position);

        if (distance > detectionRange || !CanSeePlayer())
            return;

        direction =
            (player.position - transform.position).normalized;

        if (distance > stopDistance)
            moveDirection = direction;

        if (distance <= shootingRange &&
            Time.time >= nextAttackTime)
        {
            Shoot(direction);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * moveSpeed;
        facePlayer();
        bool canSee = CanSeePlayer();
        animator.SetBool("idle", !canSee);
    }

    bool CanSeePlayer()
    {
        Vector2 direction = player.position - transform.position;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            direction.normalized,
            direction.magnitude,
            wallLayers);

        return hit.collider == null;
    }

    void Shoot(Vector2 direction)
    {
        if (projectilePrefab == null)
            return;

        Vector3 spawnPosition = firePoint != null
            ? firePoint.position
            : transform.position;

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity);

        EnemyProjectile bullet =  projectile.GetComponent<EnemyProjectile>();

        if (bullet != null) bullet.SetDirection(direction);
    // Plays sound when the enemy shoots
        if (audioHandler.Instance != null && projectileSound != null)
        {
            audioHandler.Instance.playSfx(projectileSound);
        }

    
    }

    void facePlayer()
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (angle < 0)
        {
            angle += 360f;
        }
        int facingDirection = Mathf.RoundToInt(angle /45f)% 8;
        animator.SetInteger("directionFacing", facingDirection);
    }
}
