using UnityEngine;
using UnityEngine.Tilemaps;

public class SnapToTileCenter : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;

    [ContextMenu("Snap to Tile Center")]
    public void SnapNow()
    {
        if (tilemap == null)
        {
            Debug.LogWarning("Tilemap is not assigned.");
            return;
        }

        Vector3Int cell = tilemap.WorldToCell(transform.position);
        Vector3 center = tilemap.GetCellCenterWorld(cell);

        center.z = transform.position.z;
        transform.position = center;
    }

    private void Start()
    {
        if (tilemap == null)
        {
            tilemap = FindFirstObjectByType<Tilemap>();
        }
        SnapNow();
    }
}
