using UnityEngine;

//One place for the color of each belt pattern. Belts, switches and the route strip all read it, so changing a color here changes it everywhere.
[CreateAssetMenu(fileName = "BeltPatternColors", menuName = "Map 2/Belt Pattern Colors")]
public class BeltPatternColors : ScriptableObject
{
    static readonly Color DefaultBridge = new Color(0.27f, 0.67f, 0.35f, 1f);
    static readonly Color DefaultBlue = new Color(0.24f, 0.51f, 0.90f, 1f);
    static readonly Color DefaultOrange = new Color(0.94f, 0.55f, 0.16f, 1f);
    static readonly Color DefaultRed = new Color(0.85f, 0.22f, 0.20f, 1f);

    [SerializeField] private Color bridge = DefaultBridge;
    [SerializeField] private Color blue = DefaultBlue;
    [SerializeField] private Color orange = DefaultOrange;
    [SerializeField] private Color red = DefaultRed;

    public Color Get(BeltPattern pattern)
    {
        switch (pattern)
        {
            case BeltPattern.Blue: return blue;
            case BeltPattern.Orange: return orange;
            case BeltPattern.Red: return red;
            default: return bridge;
        }
    }

    //Used when no colors asset is assigned
    public static Color Fallback(BeltPattern pattern)
    {
        switch (pattern)
        {
            case BeltPattern.Blue: return DefaultBlue;
            case BeltPattern.Orange: return DefaultOrange;
            case BeltPattern.Red: return DefaultRed;
            default: return DefaultBridge;
        }
    }

    public static Color For(BeltPatternColors colors, BeltPattern pattern)
    {
        return colors != null ? colors.Get(pattern) : Fallback(pattern);
    }
}
