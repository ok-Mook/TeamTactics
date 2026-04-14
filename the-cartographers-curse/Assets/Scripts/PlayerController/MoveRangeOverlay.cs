using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MoveRangeOverlay : MonoBehaviour
{
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private Tilemap wallMap;
    [SerializeField] private Tilemap overlayMap;
    [SerializeField] private Tile moveOverlayTile;
    [SerializeField] private Tile attackOverlayTile;
    [SerializeField] private Tile healOverlayTile;
    [SerializeField] private GridOccupancy occupancy;
    private Tile overlayTile;
    

    private readonly HashSet<Vector3Int> inRange = new();
    private readonly HashSet<Vector3Int> moveCells = new();
    private Dictionary<Vector3Int, Vector3Int> cameFrom = new();
    public readonly HashSet<Unit> inRangeUnits = new();

    public bool IsInRange(Vector3Int cell) => inRange.Contains(cell);
    public bool IsMoveCell(Vector3Int cell) => moveCells.Contains(cell);
    
    public IReadOnlyCollection<Vector3Int> InRangeCells => inRange;
    public IReadOnlyCollection<Vector3Int> MoveCells => moveCells;

    public void FindPath(Vector3Int startCell, int minRange, int maxRange, HashSet<Vector3Int> occupiedCells, UnitAbility ability)
    {
        HideTiles();
        inRange.Clear();
        moveCells.Clear();
        inRangeUnits.Clear();
        cameFrom.Clear();

        Queue<Vector3Int> queue = new();
        Dictionary<Vector3Int, int> dist = new();

        queue.Enqueue(startCell);
        dist[startCell] = 0;

        inRange.Add(startCell);
        moveCells.Add(startCell);
        overlayTile = moveOverlayTile;
        if (ability != null)
        {
            if (ability.isHeal || ability.isBuff) overlayTile = healOverlayTile;
            else overlayTile = attackOverlayTile;
        }
        overlayMap.SetTile(startCell, overlayTile);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            int d = dist[current];
            if (d >= maxRange) continue;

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
                int newDist = dist[cell];
                
                if (newDist >= minRange && newDist <= maxRange)
                {
                    inRange.Add(cell); // Include Enemies
                    overlayMap.SetTile(cell, overlayTile);
                    moveCells.Add(cell);  
                }

                // Can't path through occupied tiles [except starting cell]
                if (occupiedCells.Contains(cell) && cell != startCell)
                {
                    occupancy.TryGetUnitAtCell(cell, out Unit curUnit);
                    inRangeUnits.Add(curUnit);
                    continue;
                }
                
                 
                
                if (newDist < maxRange)
                {
                    queue.Enqueue(cell);
                }
                cameFrom[cell] = current;
            }
        }
    }

    public void HideTiles()
    {
        foreach (var pos in overlayMap.cellBounds.allPositionsWithin)
            overlayMap.SetTile(pos, null);
    }
    
    public List<Vector3Int> GetPath(Vector3Int start, Vector3Int end)
    {
        List<Vector3Int> path = new();

        if (!cameFrom.ContainsKey(end))
            return path;

        Vector3Int current = end;

        while (current != start)
        {
            path.Add(current);
            current = cameFrom[current];
        }

        path.Reverse();
        return path;
    }
    
    public int GetPathDistance(Vector3Int start, Vector3Int end)
    {
        List<Vector3Int> path = GetPath(start, end);
        if (path.Count == 0 && start != end)
            return int.MaxValue;

        return path.Count;
    }
}