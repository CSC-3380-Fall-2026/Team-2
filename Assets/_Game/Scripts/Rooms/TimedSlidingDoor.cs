using UnityEngine;

//Two door halves that slowly slide shut over closeDuration seconds (Map 2 Room 1).
//Once fully closed, touching the door kills the player. Restarts open after every respawn. Opens once keyId is picked up (dying with it reloads the room) and stays open once it has been collected.
public class TimedSlidingDoor : MonoBehaviour, iSaveData
{
    [SerializeField] private float closeDuration = 20f;
    [SerializeField] private string keyId = "Map2_Key1";
    //Halves move from their open position (where they are placed) to their closed offset
    [SerializeField] private Rigidbody2D leftHalf;
    [SerializeField] private Rigidbody2D rightHalf;
    [SerializeField] private Vector2 leftClosedOffset;
    [SerializeField] private Vector2 rightClosedOffset;
    [SerializeField] private Color closedColor = new Color(0.8f, 0.15f, 0.15f, 1f);

    private Vector2 leftOpenPos;
    private Vector2 rightOpenPos;
    private Color openColor = Color.white;
    private float timer;
    private bool keyCollected;

    public bool IsClosed { get; private set; }

    void Awake()
    {
        leftOpenPos = leftHalf.position;
        rightOpenPos = rightHalf.position;
        SpriteRenderer sr = leftHalf.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            openColor = sr.color;
        }

        //Lets the halves report player contact back to this door
        leftHalf.gameObject.AddComponent<DoorHalfContact>().door = this;
        rightHalf.gameObject.AddComponent<DoorHalfContact>().door = this;

        Player.Respawned += ResetDoor;
        KeyItem.PickedUp += OnKeyCollected;
    }

    void OnDestroy()
    {
        Player.Respawned -= ResetDoor;
        KeyItem.PickedUp -= OnKeyCollected;
    }

    void FixedUpdate()
    {
        if (keyCollected)
        {
            return;
        }

        timer += Time.fixedDeltaTime;
        float t = closeDuration > 0f ? Mathf.Clamp01(timer / closeDuration) : 1f;
        leftHalf.MovePosition(leftOpenPos + leftClosedOffset * t);
        rightHalf.MovePosition(rightOpenPos + rightClosedOffset * t);

        if (!IsClosed && t >= 1f)
        {
            IsClosed = true;
            SetColor(closedColor);
        }
    }

    public void ResetDoor()
    {
        timer = 0f;
        IsClosed = false;
        SetColor(openColor);
        leftHalf.position = leftOpenPos;
        rightHalf.position = rightOpenPos;
    }

    void OnKeyCollected(string collectedId)
    {
        if (collectedId == keyId)
        {
            OpenForGood();
        }
    }

    void OpenForGood()
    {
        keyCollected = true;
        ResetDoor();
    }

    //Called by the halves when the player touches them
    public void OnPlayerTouch(Player player)
    {
        if (IsClosed && !keyCollected && !player.isDead)
        {
            player.Death();
        }
    }

    void SetColor(Color color)
    {
        foreach (Rigidbody2D half in new[] { leftHalf, rightHalf })
        {
            SpriteRenderer sr = half != null ? half.GetComponent<SpriteRenderer>() : null;
            if (sr != null)
            {
                sr.color = color;
            }
        }
    }

    public void loadData(SaveData data)
    {
        if (data.collectedKeys != null && data.collectedKeys.Contains(keyId))
        {
            OpenForGood();
        }
    }

    //Keys are written by KeyItem, the door only reads them
    public void saveData(ref SaveData data) { }
}
