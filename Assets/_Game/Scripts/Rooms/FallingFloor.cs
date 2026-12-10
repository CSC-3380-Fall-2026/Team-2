using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

public class FallingFloor : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Transform player;
    [SerializeField] private float fallDelay = 1.5f;   // seconds before the tile disappears

    // cells that have already started falling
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
        removeTile(cell);
        removeTile(cell + Vector3Int.up);
        removeTile(cell + Vector3Int.down);
        removeTile(cell + Vector3Int.left);
        removeTile(cell + Vector3Int.right);
    }

    //Remembers each tile's original state before removing it. The first record wins.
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

    //Cancels pending falls and restores every tile so the floor can fall again.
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

    public static void ResetInScene(Scene scene) {
        foreach (FallingFloor floor in FindObjectsByType<FallingFloor>(FindObjectsInactive.Include)) {
            if (floor.gameObject.scene == scene) {
                floor.ResetFloor();
            }
        }
    }
}