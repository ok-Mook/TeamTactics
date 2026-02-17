using UnityEngine;
using UnityEngine.Tilemaps;

public class GridSnap3D : MonoBehaviour
{
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Transform unitFoot;
    [SerializeField] private Vector3Int cellToSnapTo = Vector3Int.zero;
    [SerializeField] private float unitHeight = 0f; // Y = Height

    [ContextMenu("Snap UnitFoot To Cell Center (XZ)")]
    private void Snap()
    {
        if (groundTilemap == null || unitFoot == null) return;

        // XZ - 3d [ No XY ] 
        Vector3 centerXY = groundTilemap.GetCellCenterWorld(cellToSnapTo);
        Vector3 centerXZ = new Vector3(centerXY.x, unitHeight, centerXY.y);

        unitFoot.position = centerXZ;
    }
}