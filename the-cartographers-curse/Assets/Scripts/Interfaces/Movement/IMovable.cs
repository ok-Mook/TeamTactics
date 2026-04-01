using UnityEngine;

public interface IMovable
{
    bool canMove { get; }
    int movementRange { get; }
    void MoveTo(Vector3Int cell);
}