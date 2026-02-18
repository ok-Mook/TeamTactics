using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MoveRangeOverlay : MonoBehaviour
{
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private Tilemap wallMap;
    [SerializeField] private Tilemap overlayMap;
    [SerializeField] private Tile overlayTile;

    private readonly List<Vector3Int> reachable = new();
    public IReadOnlyList<Vector3Int> ReachableTiles => reachable;

    public void Show(Vector3Int startCell, int range)
    {
        Clear();
        reachable.Clear();

        Queue<Vector3Int> queue = new();
        Dictionary<Vector3Int, int> dist = new();

        queue.Enqueue(startCell);
        dist[startCell] = 0;
        reachable.Add(startCell);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            int d = dist[current];
            if (d >= range) continue;

            Vector3Int[] adjacent =
            {
                current + Vector3Int.up,
                current + Vector3Int.down,
                current + Vector3Int.left,
                current + Vector3Int.right
            };

            foreach (var cell in adjacent)
            {
                if (!groundMap.HasTile(cell)) continue;
                if (dist.ContainsKey(cell)) continue;
                if (wallMap.HasTile(cell)) continue;

                dist[cell] = d + 1;
                queue.Enqueue(cell);
                reachable.Add(cell);
                overlayMap.SetTile(cell, overlayTile);
            }
        }
    }

    public void Clear()
    {
        foreach (var pos in overlayMap.cellBounds.allPositionsWithin)
            overlayMap.SetTile(pos, null);
    }
}