using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FallingFloor : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;        // drag FallingFloor's Tilemap here
    [SerializeField] private Transform player;       // drag the Player here
    [SerializeField] private float fallDelay = 1.5f;   // seconds before the tile disappears

    // cells that have already started falling
    private HashSet<Vector3Int> triggeredCells = new HashSet<Vector3Int>();

    void Update()
    {
        //Arriving from another scene destroys this scene's own Player, so switch to the one that survived
        if (player == null)
        {
            GameObject livePlayer = GameObject.FindWithTag("Player");
            if (livePlayer == null)
            {
                return;
            }
            player = livePlayer.transform;
        }

        Vector3Int cell = tilemap.WorldToCell(player.position);
        
        if (tilemap.GetTile(cell) == null)
        {
            return;
        }
        
        if (triggeredCells.Contains(cell))
        {
            return;
        }
        
        triggeredCells.Add(cell);
        StartCoroutine(FallRoutine(cell));
    }

    private IEnumerator FallRoutine(Vector3Int cell)
    {
        yield return new WaitForSeconds(fallDelay);

        tilemap.SetTile(cell, null);
        tilemap.SetTile(cell + Vector3Int.up, null);
        tilemap.SetTile(cell + Vector3Int.down, null);
        tilemap.SetTile(cell + Vector3Int.left, null);
        tilemap.SetTile(cell + Vector3Int.right, null);
    }
}