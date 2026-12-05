using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 3;
    [SerializeField] private int health;
    public int CurrentHealth => health;
    internal enemyResetHandler RoomReset { get; set; }

    void Start()
    {
        health = maxHealth;
    }

    //Applies damage. tracks enemy death so death can be turned on or off.
    public void TakeDamage(int damage) {
        if (damage <= 0 || health <= 0) return;
        health -= damage;

        if (health > 0) {
            return;
        }

        if (RoomReset != null) {
            RoomReset.RecordDeath(this);
            gameObject.SetActive(false);
        }
        else {
            Destroy(gameObject);
        }
    }

    internal void applyRoomState(Vector2 startPosition, bool alive, bool checkpointReload) {
        //restarts boss fight
        TryGetComponent(out BossEnemyAI boss);
        bool restartFight = checkpointReload && boss != null;
        
        if (restartFight) {
            boss.ClearSpawnedMinions();
        }

        if (!alive) {
            health = 0;
            gameObject.SetActive(false);
            return;
        }

        bool revived = !gameObject.activeSelf;
        if (revived || restartFight) {
            health = maxHealth;
        }

        transform.position = new Vector3(startPosition.x, startPosition.y, transform.position.z);
        if (TryGetComponent(out Rigidbody2D body)) {
            body.position = startPosition;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
        }

        if (TryGetComponent(out EnemyAI melee)) {
            melee.ResetRoomMovement(startPosition);
        }
        if (TryGetComponent(out RangedEnemyAI ranged)) {
            ranged.ResetRoomMovement(revived);
        }
        if (boss != null) {
            boss.ResetRoomMovement(revived || restartFight);
        }
        
        gameObject.SetActive(true);
    }
}