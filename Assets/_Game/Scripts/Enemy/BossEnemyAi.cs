using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(Rigidbody2D))]
public class BossEnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.5f;
    public float detectionRange = 12f;
    public float stopDistance = 4f;
    private float initMoveSpeed;

    [Header("Projectile Attack")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float shootingRange = 8f;
    public float attackCooldown = 2f;

    public AudioClip projectileSound; //adds projectile sound

    [Header("Summoning")]
    public GameObject minionPrefab;
    public float spawnDistance = 2f;



    public AudioClip summonSound; //adds sound
    private readonly List<GameObject> spawnedMinions = new();

    [Header("Boss Music")]
    public AudioClip bossMusic;
    public AudioClip explorationMusic;

    private bool bossMusicPlaying = false; //entirely for the music

    //True once the player has come within detection range. The boss health bar shows while this is on.
    public bool InFight { get; private set; }

    private Transform player;
    private EnemyHealth bossHealth;
    private Rigidbody2D rb;

    private float nextAttackTime;
    private bool phaseOneStarted = false;
    private bool phaseTwoStarted = false;

    private Vector2 moveDirection;    

    void Start()
    {
        bossHealth = GetComponent<EnemyHealth>();
        rb = GetComponent<Rigidbody2D>();
        initMoveSpeed = moveSpeed;
    }

    //Clears movement after reposition. restores original 
    //speed, and boss phases after revival 
    internal void ResetRoomMovement(bool revived) {
        moveDirection = Vector2.zero;
        if (!revived) {
            return;
        }
        StopBossMusic(); // resets music on player death/restart
        InFight = false;

        if (phaseTwoStarted) {
            moveSpeed = initMoveSpeed;
        }

        phaseOneStarted = false;
        phaseTwoStarted = false;
        nextAttackTime = 0f;
    }

    void Update()
    {
        if (player == null)
        {
            GameObject target =
                GameObject.FindGameObjectWithTag("Player");

            if (target != null)
                player = target.transform;
        }

        //Minion waves trigger at a fraction of max health, set in the CombatSettings asset
        CombatSettings settings = CombatSettings.Instance;
        if (bossHealth.CurrentHealth <= bossHealth.maxHealth * settings.bossFirstSummonPercent && !phaseOneStarted)
        {
            phaseOneStarted = true;
            SpawnMinions(3);
        }

        if (bossHealth.CurrentHealth <= bossHealth.maxHealth * settings.bossSecondSummonPercent && !phaseTwoStarted)
        {
            phaseTwoStarted = true;
            SpawnMinions(3);
            moveSpeed = 2.5f;
        }

        moveDirection = Vector2.zero;

        if (player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > detectionRange)
            return;
        InFight = true;
        if (!bossMusicPlaying && bossMusic != null &&
    audioHandler.Instance != null)
        {
            audioHandler.Instance.playMusic(bossMusic);
            bossMusicPlaying = true;
        } // For music

        Vector2 direction =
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
        rb.MovePosition(
            rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime
        );
    }

    void Shoot(Vector2 direction)
    {
        if (projectilePrefab == null || firePoint == null)
            return;

        GameObject bullet = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        EnemyProjectile projectile =
            bullet.GetComponent<EnemyProjectile>();

        if (projectile != null)
            projectile.SetDirection(direction);

        // Plays the projectile shooting sound
        if (audioHandler.Instance != null && projectileSound != null)
        {
            audioHandler.Instance.playSfx(projectileSound);
        }
    }

    void SpawnMinions(int amount)
    {
        if (minionPrefab == null)
        {
            Debug.LogWarning("Boss minion prefab is missing!");
            return;
        }

        for (int i = 0; i < amount; i++)
        {
            float angle = i * Mathf.PI * 2f / amount;

            Vector3 offset = new Vector3(
                Mathf.Cos(angle),
                Mathf.Sin(angle),
                0f
            ) * spawnDistance;

            GameObject minion = Instantiate(
                minionPrefab,
                transform.position + offset,
                Quaternion.identity
            );
            spawnedMinions.Add(minion);
            if (minion.TryGetComponent(out EnemyHealth minionHealth))
                minionHealth.MarkAsMinion();
        }

        // Plays sound when the boss summons enemies
        if (audioHandler.Instance != null && summonSound != null)
        {
            audioHandler.Instance.playSfx(summonSound);
        }

        Debug.Log("Boss spawned " + amount + " enemies!");
    }

    //Removes survivng minions from previous boss attempt.
    internal void ClearSpawnedMinions() {
        foreach (GameObject minion in spawnedMinions) {
            if (minion != null) {
                minion.SetActive(false);
                Destroy(minion);
            }
        }
    
    spawnedMinions.Clear();
    }
    private void StopBossMusic()
    {
        if (!bossMusicPlaying)
            return;

        bossMusicPlaying = false;

        if (audioHandler.Instance != null &&
            explorationMusic != null)
        {
            audioHandler.Instance.playMusic(explorationMusic);
        }
    } //restores background music

    private void OnDisable()
    {
        InFight = false;
        StopBossMusic();
    }
}