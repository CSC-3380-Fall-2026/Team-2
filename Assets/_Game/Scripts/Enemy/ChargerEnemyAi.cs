
using UnityEngine;






[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class ChargerEnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float detectionRange = 10f; public float chargeRange = 6f;

    [Header("Charge Settings")]
    public float chargeSpeed = 12f;
    public float chargeDuration = 0.5f;
    public float warningTime = 0.8f;
    public float recoveryTime = 2f;
    public int chargeDamage = 2;
    private bool hasHitPlayer = false;

    private Rigidbody2D rb;
    private Transform player;
    private SpriteRenderer sprite;
    private Color originalColor;
    private Vector2 chargeDirection;
    private float timer;

    private enum State
    {
        Chasing,Warning,Charging,Recovering
    }

    private State currentState = State.Chasing;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

        if (sprite != null)
            originalColor = sprite.color;
    }

    void FixedUpdate()
    {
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

        switch (currentState)
        {
            case State.Chasing:

                rb.linearVelocity = Vector2.zero;

                if (distance > detectionRange)
                    break;

                if (distance <= chargeRange)
                {
                    chargeDirection = direction;
                    timer = warningTime;
                    currentState = State.Warning;
                }
                else
                {
                    rb.linearVelocity = direction * moveSpeed;
                }

                break;

            case State.Warning:

                rb.linearVelocity = Vector2.zero;

                if (sprite != null)
                {
                    sprite.color =
                        Mathf.PingPong(Time.time * 10f, 1f) > 0.5f
                        ? Color.red : originalColor;
                }

                timer -= Time.fixedDeltaTime;

                if (timer <= 0)
                {
                    if (sprite != null)
                        sprite.color = originalColor;

                    timer = chargeDuration;
                    hasHitPlayer = false;
                    currentState = State.Charging; // last change on test run
                }

                break;

            case State.Charging:

                rb.linearVelocity =
                    chargeDirection * chargeSpeed;

                timer -= Time.fixedDeltaTime;

                if (timer <= 0)
                {
                    rb.linearVelocity = Vector2.zero;
                    timer = recoveryTime;
                    currentState = State.Recovering;
                }

                break;

            case State.Recovering:

                rb.linearVelocity = Vector2.zero;

                timer -= Time.fixedDeltaTime;

                if (timer <= 0)
                    currentState = State.Chasing;

                break;
                
                //note to self: finish seri if needed
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        DamagePlayer(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        DamagePlayer(collision);
    }

    void DamagePlayer(Collision2D collision)
    {
        if (currentState != State.Charging || hasHitPlayer)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth health =
                collision.gameObject.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(chargeDamage);
                hasHitPlayer = true;
            }
        }
    }
}
