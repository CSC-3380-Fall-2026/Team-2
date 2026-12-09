
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 8f;
    public float lifetime = 4f;

    private Vector2 direction;
    private bool deflected;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (deflected) return; //already bounced off, can't hurt the player anymore

            Player player = other.GetComponent<Player>();
            if (player != null && !player.isDead &&
                player.ImpactSpeed >= CombatSettings.Instance.speedThreshold)
            {
                Deflect(other);
                return;
            }

            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
                health.TakeHit(false);

            Destroy(gameObject);
        }
        else if (!other.isTrigger && other.TryGetComponent(out EnemyHealth enemy))
        {
            //Only bounced projectiles hurt enemies; enemy shots still pass through their allies
            if (!deflected) return;

            enemy.TakeDamage(CombatSettings.Instance.deflectedProjectileDamage);
            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }

    //Bounces the projectile off the fast-moving player, mirrored around the point of contact
    void Deflect(Collider2D playerCollider)
    {
        Vector2 normal = (Vector2)transform.position - (Vector2)playerCollider.bounds.center;
        normal = normal.sqrMagnitude > 0.0001f ? normal.normalized : -direction;

        Vector2 reflected = Vector2.Reflect(direction, normal);
        //A glancing hit from behind could still point into the player; always send it away
        if (Vector2.Dot(reflected, normal) <= 0f)
            reflected = normal;

        direction = reflected.normalized;
        deflected = true;
        Debug.Log("Player deflected a projectile");
    }
}
