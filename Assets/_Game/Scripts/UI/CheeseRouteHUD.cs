using UnityEngine;
using UnityEngine.UI;

//Strip at the top of the screen showing how far the cheese is along the belt route.
//Each segment child stands for one belt run and is tinted with its pattern color. Switched-off segments are dimmed, and the next one flashes red when it is off.
//Shown while the cheese rides the route, hidden when it falls or sits on the goal button.
[RequireComponent(typeof(CanvasGroup))]
public class CheeseRouteHUD : MonoBehaviour
{
    [SerializeField] private PushableBlock cheese;
    [SerializeField] private BlockPressureButton goal;
    //Belt runs in the order the cheese travels them, one segment per belt
    [SerializeField] private ConveyorBelt[] route;
    [SerializeField] private Image[] segments;
    //Sibling of the segments, moved along them to the cheese's position
    [SerializeField] private RectTransform marker;

    [Header("Look")]
    [SerializeField] private Color offColor = new Color(0.25f, 0.25f, 0.3f, 0.6f);
    [SerializeField] private Color dangerColor = new Color(1f, 0.1f, 0.1f, 1f);
    [SerializeField] private float flashRate = 6f;
    //Keeps the strip up this long after the cheese leaves a belt, so seams between belts don't flicker it
    [SerializeField] private float lingerTime = 0.4f;
    //Only used by Fit Segments To Route
    [SerializeField] private float segmentGap = 3f;

    private Vector2[] beltStart;
    private float[] beltLength;
    private BoxCollider2D[] areas;
    private CanvasGroup group;
    private int currentSegment = -1;
    private float lastOnRouteTime = float.NegativeInfinity;

    public bool IsShowing => group != null && group.alpha > 0f;
    public int CurrentSegment => currentSegment;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;

        if (route == null)
        {
            route = new ConveyorBelt[0];
        }
        if (segments == null || segments.Length != route.Length)
        {
            Debug.LogWarning($"{name} needs one segment per route belt ({route.Length}).", this);
        }
        MeasureRoute();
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
        }
    }

    void Update()
    {
        if (cheese == null || route.Length == 0 || segments.Length != route.Length)
        {
            return;
        }

        int found = FindSegment(out float along);
        if (found >= 0)
        {
            currentSegment = found;
            lastOnRouteTime = Time.time;
            PlaceMarker(found, along);
        }

        bool onGoal = goal != null && goal.CheeseHeld;
        bool showing = !onGoal && Time.time - lastOnRouteTime <= lingerTime;
        group.alpha = showing ? 1f : 0f;
        if (showing)
        {
            TintSegments();
        }
    }

    void PlaceMarker(int index, float along)
    {
        if (marker == null)
        {
            return;
        }
        RectTransform segment = segments[index].rectTransform;
        Rect rect = segment.rect;
        Vector3 local = segment.localPosition;
        marker.localPosition = new Vector3(local.x + rect.xMin + along * rect.width, local.y + rect.center.y, marker.localPosition.z);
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
                segments[i].color = route[i].SurfaceColor;
            }
            else if (i == currentSegment + 1)
            {
                segments[i].color = flashOn ? dangerColor : offColor;
            }
            else
            {
                segments[i].color = offColor;
            }
        }
    }

    void OnCheeseFell()
    {
        lastOnRouteTime = float.NegativeInfinity;
        currentSegment = -1;
        group.alpha = 0f;
    }

    //Sizes each segment by how long the cheese rides its belt (length / speed) and lines them up across this strip.
    //Run it from the component's menu after changing the route.
    [ContextMenu("Fit Segments To Route")]
    void FitSegmentsToRoute()
    {
        if (route == null || segments == null || segments.Length != route.Length)
        {
            Debug.LogWarning($"{name} needs one segment per route belt before fitting.", this);
            return;
        }

        float[] rideTime = new float[route.Length];
        float total = 0f;
        for (int i = 0; i < route.Length; i++)
        {
            rideTime[i] = route[i] != null ? Mathf.Max(0.01f, route[i].Length) / Mathf.Max(0.01f, route[i].Speed) : 0f;
            total += rideTime[i];
        }

        float stripWidth = ((RectTransform)transform).rect.width;
        float usable = Mathf.Max(0f, stripWidth - segmentGap * Mathf.Max(0, route.Length - 1));
        float x = -stripWidth / 2f;
        for (int i = 0; i < route.Length; i++)
        {
            RectTransform rt = segments[i].rectTransform;
#if UNITY_EDITOR
            UnityEditor.Undo.RecordObjects(new Object[] { rt, segments[i] }, "Fit Segments To Route");
#endif
            float width = total > 0f ? usable * rideTime[i] / total : 0f;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(width, rt.sizeDelta.y);
            rt.anchoredPosition = new Vector2(x + width / 2f, 0f);
            if (route[i] != null)
            {
                segments[i].color = route[i].SurfaceColor;
            }
            x += width + segmentGap;
        }
    }
}
