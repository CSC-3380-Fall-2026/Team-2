using UnityEngine;
using UnityEngine.UI;

//Strip at the top of the screen showing how far the cheese is along the belt route.
//One segment per belt run, sized by how long the cheese rides it (length / speed) and tinted with its pattern color. Switched-off segments are dimmed, and the next one flashes red when it is off.
//Shown while the cheese rides the route, hidden when it falls or sits on the goal button.
public class CheeseRouteHUD : MonoBehaviour
{
    [SerializeField] private PushableBlock cheese;
    [SerializeField] private BlockPressureButton goal;
    //Belt runs in the order the cheese travels them, each segment takes its belt's color
    [SerializeField] private ConveyorBelt[] route;

    [Header("Look")]
    [SerializeField] private float stripWidth = 420f;
    [SerializeField] private float stripHeight = 12f;
    [SerializeField] private float segmentGap = 3f;
    [SerializeField] private float markerSize = 20f;
    [SerializeField] private Color markerColor = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] private Color markerOutline = new Color(0.1f, 0.08f, 0f, 1f);
    [SerializeField] private Color offColor = new Color(0.25f, 0.25f, 0.3f, 0.6f);
    [SerializeField] private Color dangerColor = new Color(1f, 0.1f, 0.1f, 1f);
    [SerializeField] private float flashRate = 6f;
    //Keeps the strip up this long after the cheese leaves a belt, so seams between belts don't flicker it
    [SerializeField] private float lingerTime = 0.4f;

    private Image[] segmentImages;
    private float[] segmentStart;
    private float[] segmentWidth;
    private Vector2[] beltStart;
    private float[] beltLength;
    private float[] rideTime;
    private BoxCollider2D[] areas;
    private RectTransform marker;
    private CanvasGroup group;
    private int currentSegment = -1;
    private float lastOnRouteTime = float.NegativeInfinity;

    public bool IsShowing => group != null && group.alpha > 0f;
    public int CurrentSegment => currentSegment;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = gameObject.AddComponent<CanvasGroup>();
        }
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;

        if (route == null)
        {
            route = new ConveyorBelt[0];
        }
        MeasureRoute();
        BuildStrip();
    }

    void OnEnable()
    {
        if (cheese != null)
        {
            cheese.Fell += OnCheeseFell;
        }
    }

    void OnDisable()
    {
        if (cheese != null)
        {
            cheese.Fell -= OnCheeseFell;
        }
    }

    //Belt geometry is read from the belt's own settings, so it works for belts that start switched off
    void MeasureRoute()
    {
        int count = route.Length;
        areas = new BoxCollider2D[count];
        beltStart = new Vector2[count];
        beltLength = new float[count];
        rideTime = new float[count];
        for (int i = 0; i < count; i++)
        {
            ConveyorBelt belt = route[i];
            if (belt == null)
            {
                continue;
            }
            areas[i] = belt.GetComponent<BoxCollider2D>();
            beltLength[i] = Mathf.Max(0.01f, belt.Length);
            beltStart[i] = (Vector2)belt.transform.position - belt.Direction * (belt.Length / 2f);
            rideTime[i] = beltLength[i] / Mathf.Max(0.01f, belt.Speed);
        }
    }

    void BuildStrip()
    {
        int count = route.Length;
        segmentImages = new Image[count];
        segmentStart = new float[count];
        segmentWidth = new float[count];

        float total = 0f;
        foreach (float time in rideTime)
        {
            total += time;
        }
        float usable = Mathf.Max(0f, stripWidth - segmentGap * Mathf.Max(0, count - 1));

        float x = 0f;
        for (int i = 0; i < count; i++)
        {
            segmentStart[i] = x;
            segmentWidth[i] = total > 0f ? usable * rideTime[i] / total : 0f;
            segmentImages[i] = MakeRect("Segment_" + (i + 1), new Vector2(segmentWidth[i], stripHeight), route[i].SurfaceColor);
            ((RectTransform)segmentImages[i].transform).anchoredPosition = new Vector2(-stripWidth / 2f + x + segmentWidth[i] / 2f, 0f);
            x += segmentWidth[i] + segmentGap;
        }

        //Cheese marker is a yellow square with a dark border, drawn over the strip
        Image outline = MakeRect("Marker", new Vector2(markerSize, markerSize), markerOutline);
        marker = (RectTransform)outline.transform;
        Image fill = MakeRect("Fill", new Vector2(markerSize - 4f, markerSize - 4f), markerColor);
        fill.transform.SetParent(marker, false);
    }

    Image MakeRect(string objectName, Vector2 size, Color color)
    {
        var go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    void Update()
    {
        if (cheese == null || route.Length == 0)
        {
            return;
        }

        int found = FindSegment(out float along);
        if (found >= 0)
        {
            currentSegment = found;
            lastOnRouteTime = Time.time;
            marker.anchoredPosition = new Vector2(-stripWidth / 2f + segmentStart[found] + along * segmentWidth[found], 0f);
        }

        bool onGoal = goal != null && goal.CheeseHeld;
        bool showing = !onGoal && Time.time - lastOnRouteTime <= lingerTime;
        group.alpha = showing ? 1f : 0f;
        if (showing)
        {
            TintSegments();
        }
    }

    //Last route belt under the cheese's center (later wins where corners overlap), with how far along it the cheese is
    int FindSegment(out float along)
    {
        along = 0f;
        Vector2 center = cheese.Body.worldCenterOfMass;
        for (int i = route.Length - 1; i >= 0; i--)
        {
            if (areas[i] == null || !route[i].gameObject.activeInHierarchy || !areas[i].OverlapPoint(center))
            {
                continue;
            }
            along = Mathf.Clamp01(Vector2.Dot(center - beltStart[i], route[i].Direction) / beltLength[i]);
            return i;
        }
        return -1;
    }

    void TintSegments()
    {
        bool flashOn = Mathf.Repeat(Time.time * flashRate, 1f) < 0.5f;
        for (int i = 0; i < route.Length; i++)
        {
            bool running = route[i] != null && route[i].gameObject.activeInHierarchy;
            if (running)
            {
                segmentImages[i].color = route[i].SurfaceColor;
            }
            else if (i == currentSegment + 1)
            {
                segmentImages[i].color = flashOn ? dangerColor : offColor;
            }
            else
            {
                segmentImages[i].color = offColor;
            }
        }
    }

    void OnCheeseFell()
    {
        lastOnRouteTime = float.NegativeInfinity;
        currentSegment = -1;
        group.alpha = 0f;
    }
}
