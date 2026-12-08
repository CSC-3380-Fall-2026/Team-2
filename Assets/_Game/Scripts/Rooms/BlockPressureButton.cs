using UnityEngine;
using UnityEngine.Tilemaps;

//Pressure button that holds the key box open while something sits on it.
//The player can stand on it to see what it does, but the box shuts as soon as they step off, so only the cheese can keep it open.
//The box never closes on top of the player. It stays open once keyId is picked up (dying with it reloads the room) or has been collected.
public class BlockPressureButton : MonoBehaviour, iSaveData
{
    [SerializeField] private PushableBlock block;
    [SerializeField] private Collider2D pad;
    //Everything that vanishes while the button is held (the key door and the key box walls)
    [SerializeField] private GameObject[] doorParts;
    [SerializeField] private string keyId = "Map2_Key3";
    [SerializeField] private SpriteRenderer face;
    [SerializeField] private Color upColor = new Color(1f, 0.84f, 0f, 1f);
    [SerializeField] private Color downColor = new Color(0.55f, 0.45f, 0f, 1f);

    private Bounds doorBounds;
    private bool hasDoorBounds;
    private bool doorShut = true;
    private bool keyCollected;

    public bool CheeseHeld { get; private set; }
    public bool PlayerHeld { get; private set; }
    public bool IsHeld => CheeseHeld || PlayerHeld;
    public bool DoorOpen => !doorShut;

    void Awake()
    {
        if (pad != null)
        {
            pad.isTrigger = true;
        }

        //Taken while the box is still shut, colliders have no bounds once they are switched off
        if (doorParts == null)
        {
            doorParts = new GameObject[0];
        }
        foreach (GameObject part in doorParts)
        {
            if (!TryGetPartBounds(part, out Bounds partBounds))
            {
                continue;
            }
            if (hasDoorBounds)
            {
                doorBounds.Encapsulate(partBounds);
            }
            else
            {
                doorBounds = partBounds;
                hasDoorBounds = true;
            }
        }

        KeyItem.PickedUp += OnKeyCollected;
    }

    void OnDestroy()
    {
        KeyItem.PickedUp -= OnKeyCollected;
    }

    bool TryGetPartBounds(GameObject part, out Bounds bounds)
    {
        bounds = new Bounds();
        if (part == null)
        {
            return false;
        }

        Tilemap tilemap = part.GetComponent<Tilemap>();
        if (tilemap != null)
        {
            tilemap.CompressBounds();
            if (tilemap.cellBounds.size.x == 0 || tilemap.cellBounds.size.y == 0)
            {
                return false;
            }
            Vector3 min = tilemap.CellToWorld(tilemap.cellBounds.min);
            Vector3 max = tilemap.CellToWorld(tilemap.cellBounds.max);
            bounds.SetMinMax(min, max);
            return true;
        }

        Collider2D partCollider = part.GetComponent<Collider2D>();
        if (partCollider == null || partCollider.bounds.size == Vector3.zero)
        {
            return false;
        }
        bounds = partCollider.bounds;
        return true;
    }

    void FixedUpdate()
    {
        CheeseHeld = block != null && pad != null && block.Body.simulated && pad.OverlapPoint(block.Body.position) && BlockPresent();
        PlayerHeld = pad != null && PlayerOnPad();
        if (face != null)
        {
            face.color = IsHeld ? downColor : upColor;
        }

        bool shouldOpen = IsHeld || keyCollected;
        if (shouldOpen && doorShut)
        {
            SetDoorShut(false);
        }
        else if (!shouldOpen && !doorShut && !PlayerInDoorway())
        {
            SetDoorShut(true);
        }
    }

    void SetDoorShut(bool shut)
    {
        doorShut = shut;
        foreach (GameObject part in doorParts)
        {
            if (part != null)
            {
                part.SetActive(shut);
            }
        }
    }

    //The block is hidden (colliders off) while it falls
    bool BlockPresent()
    {
        Collider2D blockCollider = block.GetComponent<Collider2D>();
        return blockCollider == null || blockCollider.enabled;
    }

    bool PlayerOnPad()
    {
        Player player = Player.instance;
        return player != null && !player.isDead && player.rb != null && pad.OverlapPoint(player.rb.worldCenterOfMass);
    }

    //Anywhere inside the box counts, so it never shuts with the player inside
    bool PlayerInDoorway()
    {
        Player player = Player.instance;
        if (!hasDoorBounds || player == null || player.isDead)
        {
            return false;
        }

        Collider2D playerCollider = player.GetComponent<Collider2D>();
        return playerCollider != null && doorBounds.Intersects(playerCollider.bounds);
    }

    void OnKeyCollected(string collectedId)
    {
        if (collectedId == keyId)
        {
            keyCollected = true;
        }
    }

    public void loadData(SaveData data)
    {
        if (data.collectedKeys != null && data.collectedKeys.Contains(keyId))
        {
            keyCollected = true;
        }
    }

    //Keys are written by KeyItem, the button only reads them
    public void saveData(ref SaveData data) { }
}
