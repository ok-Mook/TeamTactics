using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MoveRangeOverlay : MonoBehaviour
{
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private Tilemap wallMap;
    [SerializeField] private Tilemap overlayMap;
    [SerializeField] private Tile overlayTile;

    private readonly HashSet<Vector3Int> inRange = new();
    private readonly HashSet<Vector3Int> moveCells = new();

    public bool IsInRange(Vector3Int cell) => inRange.Contains(cell);
    public bool IsMoveCell(Vector3Int cell) => moveCells.Contains(cell);
    
    public IReadOnlyCollection<Vector3Int> InRangeCells => inRange;
    public IReadOnlyCollection<Vector3Int> MoveCells => moveCells;

    public void FindPath(Vector3Int startCell, int range, HashSet<Vector3Int> occupiedCells)
    {
        HideTiles();
        inRange.Clear();
        moveCells.Clear();

        Queue<Vector3Int> queue = new();
        Dictionary<Vector3Int, int> dist = new();

        queue.Enqueue(startCell);
        dist[startCell] = 0;

        inRange.Add(startCell);
        moveCells.Add(startCell);
        overlayMap.SetTile(startCell, overlayTile);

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

                // includes enemies
                // Todo : display overlay once defenders are dead. 
                inRange.Add(cell);

                // Can't path through occupied tiles [except starting cell]
                if (occupiedCells.Contains(cell) && cell != startCell)
                    continue;

                moveCells.Add(cell);
                queue.Enqueue(cell);

                overlayMap.SetTile(cell, overlayTile);
            }
        }
    }

    public void HideTiles()
    {
        foreach (var pos in overlayMap.cellBounds.allPositionsWithin)
            overlayMap.SetTile(pos, null);
    }
}