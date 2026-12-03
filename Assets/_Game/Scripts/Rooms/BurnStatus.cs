using System;
using UnityEngine;

//Tracks whether the player is on fire (Map 2 Room 2). Once lit, the player has burnDuration
//seconds before bursting into flames and dying. The timer is never refilled while burning.
public class BurnStatus : MonoBehaviour
{
    [SerializeField] private float burnDuration = 10f;
    [SerializeField] private Color burnColor = new Color(1f, 0.45f, 0.1f, 1f);
    //Last few seconds the player flashes faster as a warning
    [SerializeField] private float warningTime = 3f;

    private float timeLeft;
    private SpriteRenderer playerSprite;
    private Color playerColor;

    public bool IsBurning { get; private set; }
    public float TimeLeft => timeLeft;

    //Fires when the fire is put out by water (not by dying)
    public event Action Extinguished;

    void Awake()
    {
        Player.Respawned += StopBurning;
    }

    void OnDestroy()
    {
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
