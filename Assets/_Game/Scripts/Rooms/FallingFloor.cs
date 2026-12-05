using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

public class FallingFloor : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;        // drag FallingFloor's Tilemap here
    [SerializeField] private Transform player;       // drag the Player here
    [SerializeField] private float fallDelay = 1.5f;   // seconds before the tile disappears

    // The "guest list": cells that have already started falling
    //Dictionary tracks tiles removed since last checkpoint load.
    private HashSet<Vector3Int> triggeredCells = new HashSet<Vector3Int>();
    private readonly Dictionary<Vector3Int, TileBase> removedTiles = new();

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

        // TODO: if there's no tile at this cell, stop here
        if (tilemap.GetTile(cell) == null)
        {
            return;
        }
        // TODO: if this cell is already on the list, stop here
        if (triggeredCells.Contains(cell))
        {
            return;
        }
        // TODO: add the cell and the 8 cells around it to the list and start its fall
        triggeredCells.Add(cell);
        StartCoroutine(FallRoutine(cell));
    }

    private IEnumerator FallRoutine(Vector3Int cell)
    {
        
        // TODO: shake the tile (we'll do this part last)

        // TODO: wait fallDelay seconds
        yield return new WaitForSeconds(fallDelay);
        // TODO: remove the tile from the tilemap
        removeTile(cell);
        removeTile(cell + Vector3Int.up);
        removeTile(cell + Vector3Int.down);
        removeTile(cell + Vector3Int.left);
        removeTile(cell + Vector3Int.right);
    }

    //Stores in memory tiles original state before removing it.
    //any overlaps result in keeping the original record.
    private void removeTile(Vector3Int cell) {
        TileBase tile = tilemap.GetTile(cell);
        if (tile == null) {
            return;
        }

        if (!removedTiles.ContainsKey(cell)) {
            removedTiles.Add(cell, tile);
        }

        tilemap.SetTile(cell, null);
    }

    //Cancels "falls" that are pending, restores tiles, and refreshes 
    //collisions. History is then cleared so tiles fall again. 
    private void ResetFloor() {
        StopAllCoroutines();
        triggeredCells.Clear();

        if (tilemap != null && removedTiles.Count > 0) {
            foreach (var entry in removedTiles) {
                tilemap.SetTile(entry.Key, entry.Value);
            }
            
            if (tilemap.TryGetComponent(out TilemapCollider2D floorCollider)) {
                floorCollider.ProcessTilemapChanges();
            }
        }
    
        removedTiles.Clear();
    }

    //Resets all falling floors that are activly loaded.
    public static void ResetInScene(Scene scene) {
        foreach (FallingFloor floor in FindObjectsByType<FallingFloor>(FindObjectsInactive.Include)) {
            if (floor.gameObject.scene == scene) {
                floor.ResetFloor();
            }
        }
    }
}