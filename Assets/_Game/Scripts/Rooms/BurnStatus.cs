using System;
using UnityEngine;

//Tracks whether the player is on fire. Once lit, the player has burnDuration seconds before bursting into flames and dying.
//Put one BurnStatus prefab in any scene that uses FlameSource, WaterPool or Torch. They find it through BurnStatus.Instance, so nothing needs to be linked by hand.
public class BurnStatus : MonoBehaviour
{
    [SerializeField] private float burnDuration = 10f;
    [SerializeField] private Color burnColor = new Color(1f, 0.45f, 0.1f, 1f);
    //Last few seconds the player flashes faster as a warning
    [SerializeField] private float warningTime = 3f;

    private float timeLeft;
    private SpriteRenderer playerSprite;
    private Color playerColor;

    //The BurnStatus in the loaded scene, or null if the scene has none
    public static BurnStatus Instance { get; private set; }

    public bool IsBurning { get; private set; }
    public float TimeLeft => timeLeft;
    public float BurnDuration => burnDuration;

    //Fires when the player catches fire
    public event Action Ignited;
    //Fires when the fire is put out by water
    public event Action Extinguished;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"More than one BurnStatus in the scene. Using {Instance.name}, ignoring {name}.", this);
            return;
        }
        Instance = this;
        Player.Respawned += StopBurning;
    }

    void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }
        Instance = null;
        Player.Respawned -= StopBurning;
    }

    public void Ignite()
    {
        Player player = Player.instance;
        if (IsBurning || player == null || player.isDead)
        {
            return;
        }

        playerSprite = player.GetComponentInChildren<SpriteRenderer>();
        if (playerSprite != null)
        {
            playerColor = playerSprite.color;
        }

        IsBurning = true;
        timeLeft = burnDuration;
        Ignited?.Invoke();
    }

    //Put out by water
    public void Extinguish()
    {
        if (!IsBurning)
        {
            return;
        }

        StopBurning();
        Extinguished?.Invoke();
    }

    void Update()
    {
        if (!IsBurning)
        {
            return;
        }

        Player player = Player.instance;
        if (player == null || player.isDead)
        {
            StopBurning();
            return;
        }

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            StopBurning();
            player.Death();
            return;
        }

        if (playerSprite != null)
        {
            float flashSpeed = timeLeft <= warningTime ? 16f : 5f;
            float t = (Mathf.Sin(Time.time * flashSpeed) + 1f) * 0.5f;
            playerSprite.color = Color.Lerp(burnColor, Color.white, t * 0.5f);
        }
    }

    void StopBurning()
    {
        if (IsBurning && playerSprite != null)
        {
            playerSprite.color = playerColor;
        }

        IsBurning = false;
        timeLeft = 0f;
    }
}
