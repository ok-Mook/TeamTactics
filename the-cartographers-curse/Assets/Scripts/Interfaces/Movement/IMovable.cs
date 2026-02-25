using UnityEngine;

public interface IMovable
{
    bool CanMove { get; }
    int MovementRange { get; }
    void MoveTo(Vector3Int cell);
}