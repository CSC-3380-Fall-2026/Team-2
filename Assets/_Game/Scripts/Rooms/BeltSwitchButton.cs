using UnityEngine;

//Floor button that turns on a belt pattern and stays pressed while that pattern is active.
//Finds the scene's BeltPatternController if none is assigned.
[RequireComponent(typeof(Collider2D))]
public class BeltSwitchButton : MonoBehaviour
{
    [SerializeField] private BeltPatternController controller;
    [SerializeField] private BeltPattern pattern = BeltPattern.Blue;
    [SerializeField] private BeltPatternColors colors;
    [SerializeField] private SpriteRenderer face;
    //How dark the face goes while pressed (0 = black, 1 = unchanged)
    [SerializeField, Range(0f, 1f)] private float pressedShade = 0.5f;
    [SerializeField] private float pressedScale = 0.85f;

    private Vector3 faceScale;

    Color UpColor => BeltPatternColors.For(colors, pattern);
    Color DownColor
    {
        get
        {
            Color up = UpColor;
            return new Color(up.r * pressedShade, up.g * pressedShade, up.b * pressedShade, up.a);
        }
    }

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        if (controller == null)
        {
            controller = FindAnyObjectByType<BeltPatternController>();
        }
        if (face != null)
        {
            faceScale = face.transform.localScale;
        }
    }

    void OnValidate()
    {
        if (face != null)
        {
            face.color = UpColor;
        }
    }

    void OnEnable()
    {
        if (controller != null)
        {
            controller.PatternChanged += OnPatternChanged;
        }
    }

    void Start()
    {
        if (controller != null)
        {
            OnPatternChanged(controller.Active);
        }
    }

    void OnDisable()
    {
        if (controller != null)
        {
            controller.PatternChanged -= OnPatternChanged;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponentInParent<Player>();
        if (controller == null || player == null || player.isDead)
        {
            return;
        }

        controller.SetPattern(pattern);
    }

    void OnPatternChanged(BeltPattern active)
    {
        if (face == null)
        {
            return;
        }

        bool pressed = active == pattern;
        face.color = pressed ? DownColor : UpColor;
        face.transform.localScale = pressed ? faceScale * pressedScale : faceScale;
    }
}
