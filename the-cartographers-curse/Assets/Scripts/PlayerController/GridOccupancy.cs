using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridOccupancy : MonoBehaviour
{
    [SerializeField] private Tilemap groundMap;

    private readonly HashSet<Vector3Int> occupiedCells = new();
    private readonly Dictionary<Vector3Int, Unit> unitByCell = new();

    // Expose as HashSet so other systems can use O(1) Contains.
    public HashSet<Vector3Int> OccupiedCells => occupiedCells;

    public void Rebuild()
    {
        occupiedCells.Clear();
        unitByCell.Clear();

        Unit[] units = FindObjectsByType<Unit>(FindObjectsSortMode.None);

        foreach (var u in units)
        {
            if (u == null) continue;

            Vector3Int cell = groundMap.WorldToCell(u.transform.position);
            occupiedCells.Add(cell);
            unitByCell[cell] = u; // if two units overlap, last wins (shouldn't happen)
        }
    }

    public bool IsOccupied(Vector3Int cell) => occupiedCells.Contains(cell);

    public bool TryGetUnitAtCell(Vector3Int cell, out Unit unit) =>
        unitByCell.TryGetValue(cell, out unit);
}