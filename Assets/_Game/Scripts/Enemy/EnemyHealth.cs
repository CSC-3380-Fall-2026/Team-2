using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Tooltip("Which health value to use from the CombatSettings asset.")]
    [SerializeField] private EnemyType enemyType = EnemyType.Normal;
    [SerializeField] private int health;
    public EnemyType Type => enemyType;
    public int maxHealth => CombatSettings.Instance.GetMaxHealth(enemyType);
    public int CurrentHealth => health;
    public bool HasBeenHit { get; private set; } //health bars stay hidden until this is true
    public bool IsMinion { get; private set; } //spawned by a Summoner or the Boss; gives reduced XP
    internal enemyResetHandler RoomReset { get; set; }

    [SerializeField] private GameObject piPickup;
    
    [Header("Enemy Sound Effects")]
    public AudioClip hitSound;
    public AudioClip deathSound; // add sound
    

    void Awake()
    {
        health = maxHealth;

        bool isBoss = enemyType == EnemyType.Boss || enemyType == EnemyType.PhaseBoss;
        if (isBoss && !TryGetComponent(out BossHealthBar _))
        {
            gameObject.AddComponent<BossHealthBar>();
        }
        else if (!isBoss && !TryGetComponent(out EnemyHealthBar _))
        {
            gameObject.AddComponent<EnemyHealthBar>();
        }
    }

    //Applies damage. tracks enemy death so death can be turned on or off. (Reworked with adding sounds)
    public void TakeDamage(int damage)
    {
        if (damage <= 0 || health <= 0) return;

        health = Mathf.Max(0, health - damage);
        HasBeenHit = true;
        Debug.Log(name + " took " + damage + " damage (" + health + "/" + maxHealth + " HP left)");

        if (health > 0)
        {
            // Plays sound when enemy takes damage
            if (audioHandler.Instance != null && hitSound != null)
            {
                audioHandler.Instance.playSfx(hitSound);
            }

            return;
        }

        GrantKillXp();

        // Plays sound when enemy dies
        if (audioHandler.Instance != null && deathSound != null)
        {
            audioHandler.Instance.playSfx(deathSound);
        }

        if (piPickup != null) {
            piPickup.SetActive(true);
        }

        if (RoomReset != null)
        {
            RoomReset.RecordDeath(this);
            gameObject.SetActive(false);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //Called by Summoners and the Boss on enemies they spawn
    public void MarkAsMinion()
    {
        IsMinion = true;
    }

    //Kill XP goes to the player when this enemy dies from damage (not when an exploding enemy blows itself up)
    void GrantKillXp()
    {
        if (Player.instance == null) return;

        CombatSettings settings = CombatSettings.Instance;
        double xp = settings.GetKillXp(enemyType);
        if (IsMinion)
        {
            xp *= settings.minionXpMultiplier;
        }
        Player.instance.AddXp(xp);
    }

    internal void applyRoomState(Vector2 startPosition, bool alive, bool checkpointReload) {
        //restarts boss fight
        TryGetComponent(out BossEnemyAI boss);
        bool restartFight = checkpointReload && boss != null;
        
        if (restartFight) {
            boss.ClearSpawnedMinions();
        }

        if (piPickup != null) {
            piPickup.SetActive(!alive);
        }

        if (!alive) {
            health = 0;
            gameObject.SetActive(false);
            return;
        }

        bool revived = !gameObject.activeSelf;
        if (revived || restartFight) {
            health = maxHealth;
            HasBeenHit = false;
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