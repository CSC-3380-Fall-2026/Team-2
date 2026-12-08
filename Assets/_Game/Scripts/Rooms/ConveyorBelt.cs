using System.Collections.Generic;
using UnityEngine;

//One straight run of the conveyor belt. Anything whose center is on the belt gets carried along at speed tiles per second.
//Sits on the Floor layer, so while it is active the player is safe over the pit underneath it.
//Pattern, length, width and direction shape and tint the belt in the editor, so a prefab can be dropped in and resized from the Inspector.
//The BeltPatternController turns belts on and off by their pattern (Bridge belts are always on).
[RequireComponent(typeof(BoxCollider2D))]
public class ConveyorBelt : MonoBehaviour
{
    [SerializeField] private BeltPattern pattern = BeltPattern.Bridge;
    [SerializeField] private BeltDirection direction = BeltDirection.Right;
    //Tiles along the direction of travel
    [SerializeField] private float length = 10f;
    //Tiles across the belt
    [SerializeField] private float width = 3f;
    [SerializeField] private float speed = 9f;

    [Header("Look")]
    [SerializeField] private BeltPatternColors colors;
    [SerializeField] private SpriteRenderer surface;

    [Header("Moving arrows")]
    [SerializeField] private Sprite arrowSprite;
    [SerializeField] private Color arrowColor = new Color(0f, 0f, 0f, 0.35f);
    [SerializeField] private float arrowSpacing = 2f;
    [SerializeField] private float arrowSize = 0.6f;

    private BoxCollider2D area;
    //Rigidbodies on the belt, with how many of their colliders are inside it
    private readonly Dictionary<Rigidbody2D, int> riders = new Dictionary<Rigidbody2D, int>();
    private readonly List<Rigidbody2D> riderList = new List<Rigidbody2D>();
    //Physics step each body was last carried on, shared by every belt so a body crossing a seam is only moved once per step
    private static readonly Dictionary<Rigidbody2D, float> lastCarried = new Dictionary<Rigidbody2D, float>();
    private readonly List<Transform> arrows = new List<Transform>();
    private float arrowOffset;

    public BeltPattern Pattern => pattern;
    public Vector2 Direction
    {
        get
        {
            switch (direction)
            {
                case BeltDirection.Left: return Vector2.left;
                case BeltDirection.Up: return Vector2.up;
                case BeltDirection.Down: return Vector2.down;
                default: return Vector2.right;
            }
        }
    }
    public float Speed => speed;
    public float Length => length;
    public Color SurfaceColor => BeltPatternColors.For(colors, pattern);

    void Awake()
    {
        area = GetComponent<BoxCollider2D>();
        area.isTrigger = true;
        ApplyShape();
        BuildArrows();
    }

    void OnValidate()
    {
        length = Mathf.Max(0.5f, length);
        width = Mathf.Max(0.5f, width);
        ApplyShape();
    }

    //Sizes the trigger and the surface strip to length x width and tints the strip with the pattern color
    void ApplyShape()
    {
        bool horizontal = direction == BeltDirection.Left || direction == BeltDirection.Right;
        Vector2 size = horizontal ? new Vector2(length, width) : new Vector2(width, length);
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        box.size = size;
        box.offset = Vector2.zero;
        if (surface != null)
        {
            surface.transform.localPosition = Vector3.zero;
            surface.transform.localScale = new Vector3(size.x, size.y, 1f);
            surface.color = SurfaceColor;
        }
    }

    void OnDisable()
    {
        riders.Clear();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (body != null)
        {
            riders.TryGetValue(body, out int count);
            riders[body] = count + 1;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (body != null && riders.TryGetValue(body, out int count))
        {
            if (count <= 1)
            {
                riders.Remove(body);
            }
            else
            {
                riders[body] = count - 1;
            }
        }
    }

    void FixedUpdate()
    {
        Vector2 step = Direction * speed * Time.fixedDeltaTime;
        riderList.Clear();
        riderList.AddRange(riders.Keys);
        if (riderList.Count == 0)
        {
            return;
        }
        foreach (Rigidbody2D body in riderList)
        {
            if (body == null)
            {
                riders.Remove(body);
                continue;
            }
            if (body.bodyType != RigidbodyType2D.Dynamic)
            {
                continue;
            }

            Player player = body.GetComponent<Player>();
            if (player != null && player.isDead)
            {
                continue;
            }

            //Only the piece under the body's center moves it, so corners never push twice
            if (!area.OverlapPoint(body.worldCenterOfMass))
            {
                continue;
            }

            //Another belt already carried it this step (its center just crossed onto this piece)
            if (lastCarried.TryGetValue(body, out float carriedAt) && carriedAt == Time.fixedTime)
            {
                continue;
            }
            lastCarried[body] = Time.fixedTime;

            //Moved by position, the player's movement code overwrites velocity every physics step
            Vector2 move = step;
            if (player == null)
            {
                //Blocks are eased onto the belt's center line so they line up for corners
                Vector2 side = new Vector2(-Direction.y, Direction.x);
                float offset = Vector2.Dot(body.worldCenterOfMass - (Vector2)area.bounds.center, side);
                float maxCorrection = speed * 0.5f * Time.fixedDeltaTime;
                move -= side * Mathf.Clamp(offset, -maxCorrection, maxCorrection);
            }
            body.position += move;
        }
    }

    void Update()
    {
        if (arrows.Count == 0)
        {
            return;
        }

        arrowOffset = Mathf.Repeat(arrowOffset + speed * Time.deltaTime, arrowSpacing);
        LayoutArrows();
    }

    //Small dashes spaced along the run that slide in the belt's direction
    void BuildArrows()
    {
        if (arrowSprite == null || arrowSpacing <= 0f)
        {
            return;
        }

        int count =Mathf.Max(1, Mathf.FloorToInt(length / arrowSpacing));
        float angle = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
        for (int i = 0; i < count; i++)
        {
            var arrow = new GameObject("Arrow_" + i);
            arrow.transform.SetParent(transform, false);
            arrow.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            arrow.transform.localScale = new Vector3(arrowSize, arrowSize * 0.35f, 1f);
            var sr = arrow.AddComponent<SpriteRenderer>();
            sr.sprite = arrowSprite;
            sr.color = arrowColor;
            //Floor layer, above the pit, so the player is drawn on top of the belt
            sr.sortingLayerName = "floor";
            sr.sortingOrder = 3;
            arrows.Add(arrow.transform);
        }
        LayoutArrows();
    }

    void LayoutArrows()
    {
        Vector2 start = (Vector2)transform.position - Direction * (length / 2f);
        for (int i = 0; i < arrows.Count; i++)
        {
            float along = Mathf.Repeat(i * arrowSpacing + arrowOffset, arrows.Count * arrowSpacing);
            arrows[i].position = start + Direction * along;
        }
    }
}
