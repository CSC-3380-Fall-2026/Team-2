using UnityEngine;

//Damages this enemy when the player runs into it fast enough. Speed, damage and cooldown come from CombatSettings.
[RequireComponent(typeof(EnemyHealth))]
public class EnemyCollisionDamage : MonoBehaviour
{
    private EnemyHealth enemyHealth;
    private float nextHit;

    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HitEnemy(collision.gameObject);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        HitEnemy(collision.gameObject);
    }

    void HitEnemy(GameObject other)
    {
        if (!other.CompareTag("Player") || Time.time < nextHit) return;
        Player player = other.GetComponent<Player>();
        if (player == null) return;

        CombatSettings settings = CombatSettings.Instance;
        int damage = settings.GetDamage(player.ImpactSpeed);
        if (damage <= 0) return;

        Debug.Log("Player hit " + name + " at speed " + player.ImpactSpeed.ToString("0.0") + " for " + damage + " damage");
        if (other.TryGetComponent(out PlayerHealth playerHealth))
        {
            playerHealth.RegisterRam();
        }
        enemyHealth.TakeDamage(damage);
        nextHit = Time.time + settings.enemyHitCooldown;
    }
}
