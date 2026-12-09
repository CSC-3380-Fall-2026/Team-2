using UnityEngine;

//Small bar over a regular enemy. Added automatically by EnemyHealth; size and colors come from CombatSettings.
//Hidden until the enemy's first hit.
[RequireComponent(typeof(EnemyHealth))]
public class EnemyHealthBar : MonoBehaviour
{
    private static Sprite pixel;

    private EnemyHealth enemyHealth;
    private SpriteRenderer enemySprite;
    private Transform barRoot;
    private SpriteRenderer background;
    private SpriteRenderer fill;

    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemySprite = GetComponent<SpriteRenderer>();
        BuildBar();
    }

    void BuildBar()
    {
        barRoot = new GameObject("HealthBar").transform;
        barRoot.SetParent(transform, false);

        background = CreatePart("Background", 10);
        fill = CreatePart("Fill", 11);
        barRoot.gameObject.SetActive(false);
    }

    SpriteRenderer CreatePart(string partName, int orderOffset)
    {
        var go = new GameObject(partName, typeof(SpriteRenderer));
        go.transform.SetParent(barRoot, false);
        var part = go.GetComponent<SpriteRenderer>();
        part.sprite = GetPixel();
        if (enemySprite != null)
        {
            part.sortingLayerID = enemySprite.sortingLayerID;
            part.sortingOrder = enemySprite.sortingOrder + orderOffset;
        }
        else
        {
            part.sortingOrder = orderOffset;
        }
        return part;
    }

    //1x1 white sprite, 1 world unit wide, pivot on the left edge so the fill shrinks toward the left
    static Sprite GetPixel()
    {
        if (pixel == null)
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            pixel = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0f, 0.5f), 1f);
        }
        return pixel;
    }

    void LateUpdate()
    {
        bool show = enemyHealth.HasBeenHit && enemyHealth.CurrentHealth > 0;
        if (barRoot.gameObject.activeSelf != show)
        {
            barRoot.gameObject.SetActive(show);
        }
        if (!show)
        {
            return;
        }

        CombatSettings settings = CombatSettings.Instance;
        float width = settings.healthBarWidth;
        float height = settings.healthBarHeight;
        float percent = Mathf.Clamp01((float)enemyHealth.CurrentHealth / Mathf.Max(1, enemyHealth.maxHealth));

        //Keep the bar upright and the same size whatever the enemy's rotation or scale
        float top = enemySprite != null ? enemySprite.bounds.max.y : transform.position.y + 0.5f;
        barRoot.position = new Vector3(transform.position.x, top + settings.healthBarOffset + height / 2f, transform.position.z);
        barRoot.rotation = Quaternion.identity;
        Vector3 parentScale = transform.lossyScale;
        barRoot.localScale = new Vector3(InverseScale(parentScale.x), InverseScale(parentScale.y), 1f);

        background.color = settings.healthBarBackground;
        background.transform.localPosition = new Vector3(-width / 2f, 0f, 0f);
        background.transform.localScale = new Vector3(width, height, 1f);

        fill.color = settings.healthBarFill;
        fill.transform.localPosition = new Vector3(-width / 2f, 0f, 0f);
        fill.transform.localScale = new Vector3(width * percent, height, 1f);
    }

    //Undoes the enemy's scale (including a flipped sprite) so the bar is always the same size and faces the same way
    static float InverseScale(float scale)
    {
        if (Mathf.Abs(scale) < 0.0001f)
        {
            return 1f;
        }
        return 1f / scale;
    }
}
