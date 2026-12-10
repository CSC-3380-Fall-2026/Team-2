using UnityEngine;

//Wide bar across the top of the screen for the Boss and Phase Boss. Lives on the BossHealthBar prefab, nested under each boss,
//so it disappears with the boss. Shown while the fight is on.
[RequireComponent(typeof(CanvasGroup))]
public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private RectTransform fill;

    private EnemyHealth enemyHealth;
    private BossEnemyAI boss;
    private PhaseBossAI phaseBoss;
    private CanvasGroup group;

    void Awake()
    {
        enemyHealth = GetComponentInParent<EnemyHealth>();
        boss = GetComponentInParent<BossEnemyAI>();
        phaseBoss = GetComponentInParent<PhaseBossAI>();
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;
    }

    void LateUpdate()
    {
        bool inFight = (boss != null && boss.InFight) || (phaseBoss != null && phaseBoss.InFight);
        bool show = enemyHealth != null && enemyHealth.CurrentHealth > 0 && (inFight || enemyHealth.HasBeenHit);
        group.alpha = show ? 1f : 0f;
        if (!show)
        {
            return;
        }

        float percent = Mathf.Clamp01((float)enemyHealth.CurrentHealth / Mathf.Max(1, enemyHealth.maxHealth));
        fill.anchorMax = new Vector2(percent, 1f);
    }
}
