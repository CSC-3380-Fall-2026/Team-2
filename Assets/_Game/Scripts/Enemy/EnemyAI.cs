using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float detectionRange = 7f;
    public float stopChasingRange = 10f;
    public float attackRange = 1.2f;
    [Tooltip("Gap between this enemy's collider and the player's that still counts as touching, so big colliders can always land a hit.")]
    public float contactReach = 0.15f;
    public float attackDelay = 1.2f;
    public Transform[] patrolPoints;
    public LayerMask wallLayers;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private Transform player;
    private Collider2D playerCollider;
    private Vector2 startPosition;
    private Vector2 moveDirection;
    private int patrolIndex;
    private float nextAttack;
    private bool chasing;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        startPosition = transform.position;
    }

    //Updates enemy home pos and clears previous states, like patrol or chase.
    internal void ResetRoomMovement(Vector2 home) {
        startPosition = home;
        moveDirection = Vector2.zero;
        patrolIndex = 0;
        chasing = false;
    }

    void Update()
    {
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
                playerCollider = foundPlayer.GetComponent<Collider2D>();
            }
        }

        Vector2 destination = startPosition;
        float distance = Mathf.Infinity;

        if (player != null)
        {
            distance = Vector2.Distance(transform.position, player.position);

            if (distance <= detectionRange && CanSeePlayer()) chasing = true;

            if (distance > Mathf.Max(detectionRange, stopChasingRange) || !CanSeePlayer()) chasing = false;
        }
        else chasing = false;

        if (chasing && player != null)
        {
            destination = player.position;
            if (distance <= attackRange || IsTouchingPlayer())
            {
                moveDirection = Vector2.zero;
                if (Time.time >= nextAttack)
                {
                    PlayerHealth health = player.GetComponent<PlayerHealth>();

                    if (health != null)
                        health.TakeHit(true);
                    nextAttack = Time.time + attackDelay;
                }
                return;
            }
        }
        else if (patrolPoints != null && patrolPoints.Length > 0)
        {
            // Go home before starting the patrol again.
            if (Vector2.Distance(transform.position, startPosition) > 0.3f)
                destination = startPosition;
            else
            {
                Transform point = patrolPoints[patrolIndex];
                if (point != null)
                {
                    destination = point.position;
                    if (Vector2.Distance(transform.position, destination) < 0.3f)
                        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                }
            }
        }

        Vector2 difference = destination - (Vector2)transform.position;
        moveDirection = difference.magnitude > 0.2f ? difference.normalized : Vector2.zero;
    }

    //Measures edge to edge, since the two colliders stop the centers from ever getting within attackRange
    bool IsTouchingPlayer()
    {
        if (bodyCollider == null || playerCollider == null || !bodyCollider.enabled || !playerCollider.enabled)
            return false;

        ColliderDistance2D gap = Physics2D.Distance(bodyCollider, playerCollider);
        return gap.isValid && gap.distance <= contactReach;
    }

    bool CanSeePlayer()
    {
        if (player == null) return false;
        Vector2 direction = player.position - transform.position;
        RaycastHit2D wall = Physics2D.Raycast(transform.position, direction.normalized,
            direction.magnitude, wallLayers);
        return wall.collider == null;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * moveSpeed;
    }

    void OnDisable()
    {
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
