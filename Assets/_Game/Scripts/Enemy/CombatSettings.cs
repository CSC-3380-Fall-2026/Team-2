using UnityEngine;

//Which health value an enemy uses from CombatSettings. Numbers are fixed so reordering never changes prefabs.
public enum EnemyType
{
    Normal = 0,
    Exploding = 1,
    Charger = 2,
    Summoner = 3,
    Tank = 4,
    Ranged = 5,
    Boss = 6,
    PhaseBoss = 7
}

//All combat numbers in one place. The asset lives at ScriptableObjects/Resources/CombatSettings.asset.
public class CombatSettings : ScriptableObject
{
    [Header("Enemy Health")]
    [Min(1)] public int normalHealth = 50;
    [Min(1)] public int explodingHealth = 50;
    [Min(1)] public int rangedHealth = 50;
    [Min(1)] public int chargerHealth = 100;
    [Min(1)] public int summonerHealth = 150;
    [Min(1)] public int tankHealth = 200;
    [Min(1)] public int bossHealth = 750;
    [Min(1)] public int phaseBossHealth = 750;

    [Header("XP Per Kill")]
    [Min(0)] public int normalXp = 10;
    [Min(0)] public int explodingXp = 10;
    [Min(0)] public int rangedXp = 15;
    [Min(0)] public int chargerXp = 20;
    [Min(0)] public int summonerXp = 30;
    [Min(0)] public int tankXp = 40;
    [Min(0)] public int bossXp = 300;
    [Min(0)] public int phaseBossXp = 300;
    [Tooltip("XP needed for one skill point. Kill XP is multiplied by the save's difficulty (Easy x1.5, Medium x1, Hard x0.5).")]
    [Min(1)] public int xpPerSkillPoint = 100;
    [Tooltip("Fraction of normal XP given by enemies spawned by a Summoner or the Boss.")]
    [Range(0f, 1f)] public float minionXpMultiplier = 0.25f;

    [Header("Player Damage")]
    [Tooltip("The player must be going at least this fast to damage an enemy.")]
    [Min(0f)] public float speedThreshold = 20f;
    [Tooltip("Damage dealt at exactly the speed threshold.")]
    [Min(0)] public int baseDamage = 50;
    [Tooltip("Damage can never go above this.")]
    [Min(0)] public int maxDamage = 250;
    [Tooltip("Speed where damage reaches Max Damage. Damage grows on a squared curve between the threshold and this speed.")]
    [Min(0f)] public float maxDamageSpeed = 60f;
    [Tooltip("Seconds before the same enemy can be damaged again.")]
    [Min(0f)] public float enemyHitCooldown = 0.3f;
    [Tooltip("Seconds after damaging an enemy that its body, melee and charge attacks can't hurt the player.")]
    [Min(0f)] public float ramGraceTime = 0.5f;

    [Header("Projectiles")]
    [Tooltip("Projectiles bounce off the player at or above Speed Threshold. A bounced projectile deals this much to the first enemy it hits.")]
    [Min(0)] public int deflectedProjectileDamage = 25;

    [Header("Boss")]
    [Tooltip("The Boss summons its first minion wave at this fraction of its health.")]
    [Range(0f, 1f)] public float bossFirstSummonPercent = 0.66f;
    [Tooltip("The Boss summons its second minion wave at this fraction of its health.")]
    [Range(0f, 1f)] public float bossSecondSummonPercent = 0.33f;

    [Header("Enemy Health Bar")]
    [Min(0.1f)] public float healthBarWidth = 1.2f;
    [Min(0.02f)] public float healthBarHeight = 0.15f;
    [Tooltip("Gap between the top of the enemy sprite and the bar, in world units.")]
    public float healthBarOffset = 0.2f;
    public Color healthBarFill = new Color(0.85f, 0.15f, 0.15f, 1f);
    public Color healthBarBackground = new Color(0.15f, 0.15f, 0.18f, 0.9f);

    [Header("Boss Health Bar")]
    [Tooltip("Size in pixels on a 1920x1080 screen.")]
    public Vector2 bossBarSize = new Vector2(800f, 24f);
    [Tooltip("Distance from the top of the screen, in pixels on a 1920x1080 screen.")]
    [Min(0f)] public float bossBarTopMargin = 40f;

    private static CombatSettings instance;

    public static CombatSettings Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Resources.Load<CombatSettings>("CombatSettings");
                if (instance == null)
                {
                    Debug.LogWarning("CombatSettings asset not found in a Resources folder. Using default values. CombatSettings.cs");
                    instance = CreateInstance<CombatSettings>();
                }
            }
            return instance;
        }
    }

    public int GetMaxHealth(EnemyType type)
    {
        switch (type)
        {
            case EnemyType.Exploding: return explodingHealth;
            case EnemyType.Ranged: return rangedHealth;
            case EnemyType.Charger: return chargerHealth;
            case EnemyType.Summoner: return summonerHealth;
            case EnemyType.Tank: return tankHealth;
            case EnemyType.Boss: return bossHealth;
            case EnemyType.PhaseBoss: return phaseBossHealth;
            default: return normalHealth;
        }
    }

    public int GetKillXp(EnemyType type)
    {
        switch (type)
        {
            case EnemyType.Exploding: return explodingXp;
            case EnemyType.Ranged: return rangedXp;
            case EnemyType.Charger: return chargerXp;
            case EnemyType.Summoner: return summonerXp;
            case EnemyType.Tank: return tankXp;
            case EnemyType.Boss: return bossXp;
            case EnemyType.PhaseBoss: return phaseBossXp;
            default: return normalXp;
        }
    }

    //0 below the threshold. Base damage at the threshold, rising on a squared curve to max damage at maxDamageSpeed.
    public int GetDamage(float speed)
    {
        if (speed < speedThreshold)
        {
            return 0;
        }

        float range = Mathf.Max(0.01f, maxDamageSpeed - speedThreshold);
        float t = Mathf.Clamp01((speed - speedThreshold) / range);
        return Mathf.RoundToInt(Mathf.Lerp(baseDamage, maxDamage, t * t));
    }
}
