using System;
using System.Collections;
using UnityEngine;

//Block the player shoves around by rolling into it (the Map 2 Room 3 cheese).
//Drops and respawns at its start when its centre is over a pit with no floor or running belt underneath, and also whenever the player respawns.
[RequireComponent(typeof(Rigidbody2D))]
public class PushableBlock : MonoBehaviour
{
    [SerializeField] private LayerMask hazardMask;
    //Floor tiles and active belts (both on the Floor layer)
    [SerializeField] private LayerMask supportMask;
    [SerializeField] private float respawnDelay = 0.3f;

    private readonly Collider2D[] hits = new Collider2D[1];
    private ContactFilter2D hazardFilter;
    private ContactFilter2D supportFilter;
    private Collider2D[] colliders;
    private Renderer[] renderers;
    private bool falling;

    public Rigidbody2D Body { get; private set; }
    public Vector2 SpawnPosition { get; private set; }

    public event Action Fell;

    void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
        SpawnPosition = Body.position;
        colliders = GetComponentsInChildren<Collider2D>();
        renderers = GetComponentsInChildren<Renderer>();
        hazardFilter = new ContactFilter2D { useTriggers = true, useLayerMask = true, layerMask = hazardMask };
        supportFilter = new ContactFilter2D { useTriggers = true, useLayerMask = true, layerMask = supportMask };
        Player.Respawned += Respawn;
    }

    void OnDestroy()
    {
        Player.Respawned -= Respawn;
    }

    void FixedUpdate()
    {
        if (falling)
        {
            return;
        }

        Vector2 centre = Body.worldCenterOfMass;
        bool overPit = Physics2D.OverlapPoint(centre, hazardFilter, hits) > 0;
        if (overPit && Physics2D.OverlapPoint(centre, supportFilter, hits) == 0)
        {
            StartCoroutine(FallRoutine());
        }
    }

    IEnumerator FallRoutine()
    {
        falling = true;
        Fell?.Invoke();
        SetPresent(false);
        yield return new WaitForSeconds(respawnDelay);
        Respawn();
    }

    public void Respawn()
    {
        StopAllCoroutines();
        Body.position = SpawnPosition;
        transform.position = SpawnPosition;
        Body.linearVelocity = Vector2.zero;
        Body.angularVelocity = 0f;
        SetPresent(true);
        falling = false;
    }

    //Hidden and non-solid while it is falling
    void SetPresent(bool present)
    {
        foreach (Collider2D col in colliders)
        {
            col.enabled = present;
        }
        foreach (Renderer r in renderers)
        {
            r.enabled = present;
        }
    }
}
