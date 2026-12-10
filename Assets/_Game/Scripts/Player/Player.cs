using System.Collections;
using System.Data.Common;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public PlayerState currentState;
    private Coroutine speedResetCoroutine;

    [Header("Phase Settings")]
    public float phaseThreshold = 15f;
    public LayerMask phaseLayers;

    [Header("Bounce Settings")]
    public PhysicsMaterial2D bounceMaterial;
    public float bounceSpeedMultiplier = 2f;
    public float bounceSpeedDuration = 1f;
    public float maxBounceSpeed = 60f;

    [Header("Spin Settings")]
    public float currentCharge;
    public float chargePerMash = 4f;
    public float maxCharge = 30f;
    public float spinDecayRate = 2f;
    public float spinDeceleration = 1f;

    public bool isSpinning;
    public bool isLaunching;


    [Header("Components")]
    public Rigidbody2D rb;
    public CircleCollider2D playerCollider;
    public GameObject playerObject;
    public static Player instance;

    [SerializeField] private Animator animator;

    [SerializeField] public CameraManager cameraManager;

    public GameObject cameraBounds;
    public Vector2 cameraCenter;

    [Header("Movement Settings")]
    [SerializeField] public float acceleration = 0.1f;
    [SerializeField] public float deceleration = 0.2f;
    [SerializeField] public float baseMaxSpeed = 20f;

    public float skillMaxSpeedBonus = 0f;
    private float appliedAccelerationBonus;
    private float appliedDecelerationBonus;
    private float appliedShieldBonus;
    private float baseShieldCount = -1f; //shields before skills, captured once
    private float bounceMaxSpeedBonus = 0f;

    public float maxSpeed => baseMaxSpeed + skillMaxSpeedBonus + bounceMaxSpeedBonus;
    public Vector2 direction;
    //Perk Stuff
    [Header("Shield Settings")]
    [SerializeField] public float numOfShield = 0;
    [SerializeField, Min(0f)] private float shieldInvulnerability = 1f;
    private float hazardImmuneUntil;
    public bool IsInvulnerable => Time.time < hazardImmuneUntil;

    //Speed going into the last physics step. Collision callbacks run after the bounce has
    //already changed rb.linearVelocity, so enemy damage reads this instead.
    public float ImpactSpeed { get; private set; }
    //[SerializeField] public float maxSpeed = 20f;

    [Header("Death Fields")]
    [SerializeField] private deathHandler playerDeathHandler;
    [SerializeField] private LayerMask deathLayerMask;
    [SerializeField] private LayerMask floorLayerMask;
    [Tooltip("How much of the player's radius must be over hazard to die (1 = the whole circle).")]
    [SerializeField, UnityEngine.Range(0.5f, 1f)] private float hazardFootprint = 0.95f;
    [SerializeField, Min(4)] private int hazardSamples = 12;
    private readonly System.Collections.Generic.List<Collider2D> hazardHits = new System.Collections.Generic.List<Collider2D>();
    public bool isDead { get; private set; }
    private static readonly int deathHash = Animator.StringToHash("Base Layer.death");
    public static event System.Action Respawned; //fired when the player gets control back after dying
    private bool physicsSimmed;
    private bool controlsBlocked => isDead || isSkillTreeOpen || (saveDataHandler.instance != null && saveDataHandler.instance.isLoading);
    public bool isSkillTreeOpen;


    [Header("Skill Points")]
    [SerializeField] public double skillPoints;
    [Tooltip("XP toward the next skill point. Every CombatSettings.xpPerSkillPoint XP becomes 1 skill point.")]
    [SerializeField] public double xp;

    [Header("Active xpMultiplier")]
    [SerializeField] public double xpMultiplier = 1.0;
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(playerObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(playerObject);
        gameObject.tag = "Player";

        //Enemy attacks look for PlayerHealth on the Player object
        if (!TryGetComponent(out PlayerHealth _))
        {
            gameObject.AddComponent<PlayerHealth>();
        }
    }
    void Start()
    {
        
        ChangeState(new PlayerIdleState(this));
        //getCameraBounds();
    }

    void Update()
    {
        if (pauseMenu.isPaused) {
            return;
        }

        //The player dies only when fully over a hazard and not touching any floor
        if (!IsInvulnerable && !playerCollider.IsTouchingLayers(floorLayerMask) && IsFullyOnHazard())
        {
            //A shield absorbs the hit and gives a short window to get off the hazard.
            if (TryUseShield())
            {
                return;
            }
            Death();
        }

        //MOST IMPORTANT FUNCTION, EVERY ACTION THAT THE PLAYER 
        //CAN DO MUST HAVE THIS IF STATEMENT AT THE VERY TOP.
        if (controlsBlocked)
        {
            return;
        }


        currentState.Update();
        HandlePhasing();
    }

    //True when the centre and every sampled point near the edge of the player's circle are over a hazard collider.
    private bool IsFullyOnHazard()
    {
        if (!playerCollider.IsTouchingLayers(deathLayerMask))
        {
            return false;
        }

        ContactFilter2D filter = new ContactFilter2D { useTriggers = true, useLayerMask = true, layerMask = deathLayerMask };
        Vector2 center = playerCollider.bounds.center;
        if (Physics2D.OverlapPoint(center, filter, hazardHits) == 0)
        {
            return false;
        }

        float radius = playerCollider.bounds.extents.x * hazardFootprint;
        for (int i = 0; i < hazardSamples; i++)
        {
            float angle = i * Mathf.PI * 2f / hazardSamples;
            Vector2 point = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            if (Physics2D.OverlapPoint(point, filter, hazardHits) == 0)
            {
                return false;
            }
        }
        return true;
    }

    //Spends one shield and starts the invulnerability window. False when there are no shields.
    public bool TryUseShield()
    {
        if (numOfShield < 1)
        {
            return false;
        }

        numOfShield -= 1;
        hazardImmuneUntil = Time.time + shieldInvulnerability;
        return true;
    }

    void FixedUpdate()
    {
        if (controlsBlocked)
        {
            ImpactSpeed = 0f;
            return;
        }

        currentState.PhysicsUpdate();
        checkRoom();

        checkMovementDirection();
        ImpactSpeed = rb.linearVelocity.magnitude;
    }

    public void ChangeState(PlayerState newState)
    {
        if (currentState != null)
        {
            currentState.Exit();
        }
        currentState = newState;
        currentState.Enter();
    }

    void OnMove(InputValue move)
    {
        if (isDead || (saveDataHandler.instance != null && saveDataHandler.instance.isLoading))
        {
            return;
        }

        direction = move.Get<Vector2>();
    }

    void OnSpin(InputValue spin)
    {
        if (controlsBlocked || pauseMenu.isPaused)
        {
            return;
        }
        if (spin.isPressed && Keyboard.current != null && Keyboard.current.ctrlKey.isPressed)
        {
            return;
        }

        isSpinning = spin.isPressed;
        if (isSpinning && !(currentState is PlayerSpinState))
        {
            currentCharge = 0f;
            ChangeState(new PlayerSpinState(this));
        }

        if (currentState is PlayerSpinState spinState)
        {
            spinState.HandleSpinInput(isSpinning);
        }
    }

    void OnShoot(InputValue shoot)
    {
        if (controlsBlocked || pauseMenu.isPaused)
        {
            return;
        }

        if (shoot != null)
        {
            isLaunching = true;
        }
    }

    void HandlePhasing()
    {
        bool canPhase = rb.linearVelocity.magnitude >= phaseThreshold;
        if (canPhase)
        {
            playerCollider.excludeLayers = phaseLayers;
        }
        else if (playerCollider.excludeLayers == phaseLayers)
        {
            Vector2 checkPosition = (Vector2)transform.position + playerCollider.offset;
            Collider2D insideWall = Physics2D.OverlapCircle(checkPosition, playerCollider.radius, phaseLayers);
            if (insideWall == null)
            {
                playerCollider.excludeLayers = 0;
            }
        }
    }

    //For the Player Bounce, The player must collide with a surface that has the same bounce material
    void OnCollisionEnter2D(Collision2D bounce)
    {
        if (bounce.collider.sharedMaterial != bounceMaterial)
        {
            return;
        }

        float bounceSpeed = Mathf.Min(
            bounce.relativeVelocity.magnitude * bounceSpeedMultiplier,
            maxBounceSpeed
        );

        bounceMaxSpeedBonus = Mathf.Max(0f, bounceSpeed - (baseMaxSpeed + skillMaxSpeedBonus));

        if (speedResetCoroutine != null)
        {
            StopCoroutine(speedResetCoroutine);
        }

        speedResetCoroutine = StartCoroutine(ResetMaxSpeed());
    }

    IEnumerator ResetMaxSpeed()
    {
        yield return new WaitForSeconds(bounceSpeedDuration);

        bounceMaxSpeedBonus = 0f;
        speedResetCoroutine = null;
    }


    void OnUnBindCamera() // for debuggin mostly
    {
        if (cameraManager != null)
        {
            cameraManager.ToggleCameraBound();
        }
    }

    void checkRoom()
    {
        if (gameObject.transform.position.x <= cameraBounds.transform.position.x - cameraBounds.transform.localScale.x/2)
        {
            cameraManager.EnterRoom(Vector2.left);
            //OnUnBindCamera();
        }
        if (gameObject.transform.position.x >= cameraBounds.transform.position.x + cameraBounds.transform.localScale.x/2)
        {
            cameraManager.EnterRoom(Vector2.right);
            //OnUnBindCamera();
        }
        if (gameObject.transform.position.y <= cameraBounds.transform.position.y - cameraBounds.transform.localScale.y/2)
        {
            cameraManager.EnterRoom(Vector2.down);
            //OnUnBindCamera();
        }
        if (gameObject.transform.position.y >= cameraBounds.transform.position.y + cameraBounds.transform.localScale.y/2)
        {
            cameraManager.EnterRoom(Vector2.up);
            //OnUnBindCamera();
        }
    }

    void checkMovementDirection()
    {
        Vector3 scale = transform.localScale;
        if(direction.x >= 0)
        {
            scale.x = 1f;
        }
        else
        {
            scale.x = 1f;
        }
        transform.localScale = scale;
        if (rb.linearVelocity.magnitude<1)
        {
            animator.SetInteger("DirectionX", 0);
            animator.SetInteger("DirectionY", 0);
        }
        else if (Mathf.Abs(rb.linearVelocity.x)>=Mathf.Abs(rb.linearVelocity.y) && rb.linearVelocity.x>0)
        {
            animator.SetInteger("DirectionX", 1);
            animator.SetInteger("DirectionY", 0);
        }
        else if (Mathf.Abs(rb.linearVelocity.x)>=Mathf.Abs(rb.linearVelocity.y) && rb.linearVelocity.x<0)
        {
            animator.SetInteger("DirectionX", -1);
            animator.SetInteger("DirectionY", 0);
        }
        else if (Mathf.Abs(rb.linearVelocity.x)<=Mathf.Abs(rb.linearVelocity.y) && rb.linearVelocity.y>0)
        {
            animator.SetInteger("DirectionX", 0);
            animator.SetInteger("DirectionY", 1);
        }
        else
        {
            animator.SetInteger("DirectionX", 0);
            animator.SetInteger("DirectionY", -1);
        }

    }

    //Checks if player is dead, has a handler, and has a rigidbody. If none are true, player dies,
    //freezes, and all controls are taken away, until the total respawn time (3 secs) has elapsed.
    public void Death()
    {
        if (controlsBlocked)
        {
            return;
        }
        if (playerDeathHandler == null || !playerDeathHandler.isActiveAndEnabled)
        {
            Debug.LogError("Add active deathHandler to the Player prefab. Player.cs", this);
            return;
        }
        if (rb == null)
        {
            Debug.LogError("Player missing RigidBody. Player.cs", this);
            return;
        }

        isDead = true;
        Debug.Log("Player Dead.");
        direction = Vector2.zero;
        currentCharge = 0f;
        ChangeState(new PlayerIdleState(this));
        isSpinning = false;
        isLaunching = false;
        physicsSimmed = rb.simulated;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = false;

        if (!playerDeathHandler.handleDeath(finishDeath, playDeathAnim())) {
            finishDeath();
        }
    }

    //Plays the death animation once and waits for it to finish.
    private IEnumerator playDeathAnim() {
        if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null || !animator.HasState(0, deathHash)) {
            yield break;
        }

        AnimatorUpdateMode previousUpdateMode = animator.updateMode;
        try {
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            animator.SetBool("isDead", true);
            animator.Update(0f);
            yield return null;
            while (animator != null && animator.isActiveAndEnabled && animator.speed > 0f) {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
                if (state.fullPathHash != deathHash || state.length <= 0f || state.normalizedTime >= 1f) {
                    break;
                }
            yield return null;
            }
        }
        finally {
            if (animator != null) {
                animator.updateMode = previousUpdateMode;
            }
        }
    }

    //Restores control to player.
    private void finishDeath() {
        direction = Vector2.zero;
        currentCharge = 0f;
        isSpinning = false;
        isLaunching = false;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = physicsSimmed;
        ChangeState(new PlayerIdleState(this));

        if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null && animator.HasState(0, deathHash)) {
            animator.SetInteger("DirectionX", 0);
            animator.SetInteger("DirectionY", 0);
            animator.SetBool("isDead", false);
            animator.Update(0f);
        }

        isDead = false;
        Respawned?.Invoke();
    }

    //Clears movement variables, moves player to spawnpoint, returns player to idle state.
    public void restoreCheckpointPos(Vector3 position) {
        if (speedResetCoroutine != null)
        {
            StopCoroutine(speedResetCoroutine);
            speedResetCoroutine = null;
        }

        bounceMaxSpeedBonus = 0f;
        direction = Vector2.zero;
        currentCharge = 0f;
        isSpinning = false;
        isLaunching = false;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.position = position;
        rb.position = (Vector2)position;

        if (playerCollider != null)
        {
            playerCollider.excludeLayers = 0;
        }

        ChangeState(new PlayerIdleState(this));
        Physics2D.SyncTransforms();
    }

    public double addSkillPoints(int pointVal)
    {
        skillPoints += pointVal * xpMultiplier;

        return skillPoints;
    }

    //Adds kill XP (scaled by the difficulty's xpMultiplier) and turns every full bar into a skill point.
    public void AddXp(double baseXp)
    {
        if (baseXp <= 0)
        {
            return;
        }

        int xpPerPoint = Mathf.Max(1, CombatSettings.Instance.xpPerSkillPoint);
        double gained = baseXp * xpMultiplier;
        xp += gained;

        int pointsEarned = 0;
        while (xp >= xpPerPoint)
        {
            xp -= xpPerPoint;
            skillPoints += 1;
            pointsEarned++;
        }

        Debug.Log("Gained " + gained + " XP (" + System.Math.Floor(xp) + "/" + xpPerPoint + ")" +
            (pointsEarned > 0 ? ", earned " + pointsEarned + " skill point(s). Total: " + skillPoints : ""));

        //Keep the run's data current so the next scene load doesn't roll XP back
        if (saveDataHandler.instance != null)
        {
            saveDataHandler.instance.recordPlayerProgress();
        }
    }

    //Applies the summed effects of all unlocked skills. Only the change since the last call is applied,
    //so re-applying on every scene load or save load never stacks the same skill twice.
    public void ApplySkillTotals(float accelerationBonus, float decelerationBonus, float maxSpeedBonus, float shieldBonus)
    {
        acceleration += accelerationBonus - appliedAccelerationBonus;
        deceleration += decelerationBonus - appliedDecelerationBonus;
        //Shields refill to full (base + skill shields) whenever skills are applied: every scene load,
        //checkpoint respawn and skill unlock. Before, each scene load added the skill shields again on top.
        if (baseShieldCount < 0f)
        {
            baseShieldCount = Mathf.Max(0f, numOfShield - appliedShieldBonus);
        }
        numOfShield = baseShieldCount + shieldBonus;
        skillMaxSpeedBonus = maxSpeedBonus;

        appliedAccelerationBonus = accelerationBonus;
        appliedDecelerationBonus = decelerationBonus;
        appliedShieldBonus = shieldBonus;
    }

    //Movement stats before any skills, used to size skill effects so they're the same in every scene
    public float BaseAcceleration => acceleration - appliedAccelerationBonus;
    public float BaseDeceleration => deceleration - appliedDecelerationBonus;
}
