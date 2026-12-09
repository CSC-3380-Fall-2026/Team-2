using UnityEngine;
using UnityEngine.UI;

//Wide bar across the top of the screen for the Boss and Phase Boss. Added automatically by EnemyHealth.
//Builds its own overlay canvas so no scene setup is needed. Shown while the fight is on.
[RequireComponent(typeof(EnemyHealth))]
public class BossHealthBar : MonoBehaviour
{
    private EnemyHealth enemyHealth;
    private BossEnemyAI boss;
    private PhaseBossAI phaseBoss;

    private CanvasGroup group;
    private RectTransform barRect;
    private Image background;
    private Image fill;

    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        boss = GetComponent<BossEnemyAI>();
        phaseBoss = GetComponent<PhaseBossAI>();
        BuildBar();
    }

    //The canvas is a child of the boss, so it disappears with it when the boss is disabled or destroyed
    void BuildBar()
    {
        var canvasObject = new GameObject("BossHealthBarCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
        canvasObject.transform.SetParent(transform, false);

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        group = canvasObject.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;

        background = CreateImage("Background", canvasObject.transform);
        barRect = background.rectTransform;
        barRect.anchorMin = barRect.anchorMax = new Vector2(0.5f, 1f);
        barRect.pivot = new Vector2(0.5f, 1f);

        fill = CreateImage("Fill", barRect);
        RectTransform fillRect = fill.rectTransform;
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.pivot = new Vector2(0f, 0.5f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
    }

    static Image CreateImage(string imageName, Transform parent)
    {
        var go = new GameObject(imageName, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.raycastTarget = false;
        return image;
    }

    void LateUpdate()
    {
        bool inFight = (boss != null && boss.InFight) || (phaseBoss != null && phaseBoss.InFight);
        bool show = enemyHealth.CurrentHealth > 0 && (inFight || enemyHealth.HasBeenHit);
        group.alpha = show ? 1f : 0f;
        if (!show)
        {
            return;
        }

        CombatSettings settings = CombatSettings.Instance;
        barRect.sizeDelta = settings.bossBarSize;
        barRect.anchoredPosition = new Vector2(0f, -settings.bossBarTopMargin);
        background.color = settings.healthBarBackground;
        fill.color = settings.healthBarFill;

        float percent = Mathf.Clamp01((float)enemyHealth.CurrentHealth / Mathf.Max(1, enemyHealth.maxHealth));
        fill.rectTransform.anchorMax = new Vector2(percent, 1f);
    }
}
