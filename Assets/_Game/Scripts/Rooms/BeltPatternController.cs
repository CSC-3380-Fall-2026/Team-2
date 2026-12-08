using System;
using UnityEngine;

//Decides which swapping belt set is running. Only one of Blue, Orange and Red is ever on.
//Every ConveyorBelt in the scene is switched by its own pattern, wherever it sits in the hierarchy. Bridge belts are never touched.
//Goes back to startPattern every time the player respawns.
public class BeltPatternController : MonoBehaviour
{
    [SerializeField] private BeltPattern startPattern = BeltPattern.Orange;

    private ConveyorBelt[] belts;

    public BeltPattern Active { get; private set; }

    public event Action<BeltPattern> PatternChanged;

    void Awake()
    {
        belts = FindObjectsByType<ConveyorBelt>(FindObjectsInactive.Include);
        Apply(startPattern);
        Player.Respawned += ResetPattern;
    }

    void OnDestroy()
    {
        Player.Respawned -= ResetPattern;
    }

    public void SetPattern(BeltPattern pattern)
    {
        if (pattern == BeltPattern.Bridge || pattern == Active)
        {
            return;
        }

        Apply(pattern);
    }

    void ResetPattern()
    {
        Apply(startPattern);
    }

    void Apply(BeltPattern pattern)
    {
        Active = pattern;
        foreach (ConveyorBelt belt in belts)
        {
            if (belt != null && belt.Pattern != BeltPattern.Bridge)
            {
                belt.gameObject.SetActive(belt.Pattern == pattern);
            }
        }
        PatternChanged?.Invoke(pattern);
    }
}
