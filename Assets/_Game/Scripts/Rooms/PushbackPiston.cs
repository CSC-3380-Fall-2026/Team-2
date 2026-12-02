using UnityEngine;

//Pushback wall (Map 2 Room 1). Every interval seconds it slams out extendDistance tiles
//in pushDirection, holds, then retracts. Touching it while it extends launches the player.
[RequireComponent(typeof(Rigidbody2D))]
public class PushbackPiston : MonoBehaviour
{
    [SerializeField] private Vector2 pushDirection = Vector2.right;
    [SerializeField] private float interval = 3f;
    [SerializeField] private float extendDistance = 3f;
    [SerializeField] private float extendTime = 0.12f;
    [SerializeField] private float holdTime = 0.3f;
    [SerializeField] private float retractTime = 0.6f;
    [SerializeField] private float launchSpeed = 35f;

    private Rigidbody2D body;
    private Vector2 restPos;
    private float cycleTimer;

    public bool IsExtending { get; private set; }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        restPos = body.position;
    }

    void FixedUpdate()
    {
        cycleTimer += Time.fixedDeltaTime;
        float cycleLength = Mathf.Max(interval, extendTime + holdTime + retractTime);
        if (cycleTimer >= cycleLength)
        {
            cycleTimer -= cycleLength;
        }

        //Waits at rest, then extend -> hold -> retract at the end of each cycle
        float moveStart = cycleLength - (extendTime + holdTime + retractTime);
        float t = cycleTimer - moveStart;
        float amount;
        IsExtending = false;

        if (t < 0f)
        {
            amount = 0f;
        }
        else if (t < extendTime)
        {
            amount = t / extendTime;
            IsExtending = true;
        }
        else if (t < extendTime + holdTime)
        {
            amount = 1f;
        }
        else
        {
            amount = 1f - (t - extendTime - holdTime) / retractTime;
        }

        body.MovePosition(restPos + pushDirection.normalized * extendDistance * Mathf.Clamp01(amount));
    }

    void OnCollisionEnter2D(Collision2D collision) => TryLaunch(collision);
    void OnCollisionStay2D(Collision2D collision) => TryLaunch(collision);

    void TryLaunch(Collision2D collision)
    {
        if (!IsExtending)
        {
            return;
        }

        Player player = collision.collider.GetComponentInParent<Player>();
        if (player == null || player.isDead || player.rb == null)
        {
            return;
        }

        player.rb.linearVelocity = pushDirection.normalized * launchSpeed;
    }
}
