using UnityEngine;

public interface IGridOccupant
{
    Vector3Int GridPosition { get; }
    void SetGridPosition(Vector3Int cell);
}