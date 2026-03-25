using System.Collections.Generic;
using UnityEditor.U2D.Aseprite;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridOccupancy : MonoBehaviour
{
    [SerializeField] private Tilemap groundMap;

    private readonly HashSet<Vector3Int> occupiedCells = new();
    private readonly Dictionary<Vector3Int, Unit> unitByCell = new();
	public bool isOccupied;

    public HashSet<Vector3Int> OccupiedCells => occupiedCells;

    public void Rebuild()
    {
        occupiedCells.Clear();
        unitByCell.Clear();

        Unit[] units = FindObjectsByType<Unit>(FindObjectsSortMode.None);
        
        foreach (var u in units)
        {

            if (u == null || !u.IsAlive) { continue; }	

  			Vector3Int cell = groundMap.WorldToCell(u.transform.position);
            occupiedCells.Add(cell);
            unitByCell[cell] = u; // If two units overlap, last wins (shouldn't happen)
        }
    }

    public void PrintOccupiedCells()
    {
        if (occupiedCells.Count > 0)
        {
            foreach (var c in occupiedCells)
            {   
                TryGetUnitAtCell(c, out Unit curOccupant);
                Debug.Log(curOccupant.Team + " at " + c);
            }
        } else
        {
            Debug.Log("No occupied tiles");
        }
    }

    public bool IsOccupied(Vector3Int cell) => occupiedCells.Contains(cell);

    public bool TryGetUnitAtCell(Vector3Int cell, out Unit unit) =>
        unitByCell.TryGetValue(cell, out unit);
}