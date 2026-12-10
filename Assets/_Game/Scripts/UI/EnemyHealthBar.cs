using UnityEngine;

//Small bar over a regular enemy. Lives on the EnemyHealthBar prefab, nested under each enemy.
//Hidden until the enemy's first hit.
public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private SpriteRenderer fill;
    //Gap between the top of the enemy sprite and the bar, in world units
    [SerializeField] private float offset = 0.2f;

    private EnemyHealth enemyHealth;
    private SpriteRenderer enemySprite;
    private float fullWidth;

    void Awake()
    {
        enemyHealth = GetComponentInParent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemySprite = enemyHealth.GetComponent<SpriteRenderer>();
        }
        fullWidth = fill.transform.localScale.x;

        if (enemySprite != null)
        {
            background.sortingLayerID = enemySprite.sortingLayerID;
            background.sortingOrder = enemySprite.sortingOrder + 10;
            fill.sortingLayerID = enemySprite.sortingLayerID;
            fill.sortingOrder = enemySprite.sortingOrder + 11;
        }
        SetVisible(false);
    }

    void LateUpdate()
    {
        bool show = enemyHealth != null && enemyHealth.HasBeenHit && enemyHealth.CurrentHealth > 0;
        SetVisible(show);
        if (!show)
        {
            return;
        }

        Transform enemy = enemyHealth.transform;
        float height = background.transform.localScale.y;
        float top = enemySprite != null ? enemySprite.bounds.max.y : enemy.position.y + 0.5f;
        transform.position = new Vector3(enemy.position.x, top + offset + height / 2f, enemy.position.z);

        //Undo the enemy's rotation and scale (including a flipped sprite) so the bar always looks the same
        transform.rotation = Quaternion.identity;
        Vector3 parentScale = transform.parent.lossyScale;
        transform.localScale = new Vector3(InverseScale(parentScale.x), InverseScale(parentScale.y), 1f);

        float percent = Mathf.Clamp01((float)enemyHealth.CurrentHealth / Mathf.Max(1, enemyHealth.maxHealth));
        Vector3 fillScale = fill.transform.localScale;
        fill.transform.localScale = new Vector3(fullWidth * percent, fillScale.y, fillScale.z);
    }

    void SetVisible(bool visible)
    {
        if (background.enabled != visible)
        {
            background.enabled = visible;
            fill.enabled = visible;
        }
    }

    static float InverseScale(float scale)
    {
        if (Mathf.Abs(scale) < 0.0001f)
        {
            return 1f;
        }
        return 1f / scale;
    }
}
