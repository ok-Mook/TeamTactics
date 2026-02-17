using UnityEngine;
using UnityEngine.Tilemaps;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// In Edit Mode, keeps a 3D Plane scaled/centered to the USED area of a Tilemap.
/// Works while painting/erasing tiles (no Play needed).
/// </summary>
[ExecuteAlways]
public class TilemapPlaneAutoFit : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Tilemap tilemap;   // your Ground tilemap
    [SerializeField] private Transform plane;   // a Unity 3D Plane (10x10)

    [Header("Options")]
    [SerializeField] private float paddingTiles = 0f;   // extra border in tiles
    [SerializeField] private float yOffset = -0.01f;    // put plane slightly below tilemap
    [SerializeField] private bool fitContinuouslyInEditor = true;

    // Unity built-in Plane mesh is 10x10 units
    private const float UnityPlaneSize = 10f;

    private BoundsInt _lastCellBounds;
    private int _lastUsedTileCount;

    private void OnEnable()
    {
        FitNow();

#if UNITY_EDITOR
        // Editor-only polling so it updates instantly while painting.
        EditorApplication.update -= EditorTick;
        EditorApplication.update += EditorTick;
#endif
    }

    private void OnDisable()
    {
#if UNITY_EDITOR
        EditorApplication.update -= EditorTick;
#endif
    }

#if UNITY_EDITOR
    private void EditorTick()
    {
        if (Application.isPlaying) return;
        if (!fitContinuouslyInEditor) return;

        // Detect changes in used area cheaply.
        var cb = tilemap != null ? tilemap.cellBounds : default;
        int used = tilemap != null ? tilemap.GetUsedTilesCount() : 0;

        if (cb != _lastCellBounds || used != _lastUsedTileCount)
        {
            FitNow();
        }
    }
#endif

    private void OnValidate() => FitNow();

    [ContextMenu("Fit Now")]
    public void FitNow()
    {
        if (tilemap == null || plane == null) return;

        // Compress bounds to the USED tiles.
        tilemap.CompressBounds();
        BoundsInt b = tilemap.cellBounds;

        _lastCellBounds = b;
        _lastUsedTileCount = tilemap.GetUsedTilesCount();

        if (_lastUsedTileCount == 0) return;

        // Center in WORLD
        Vector3 centerWorld = tilemap.GetCellCenterWorld(b.position + new Vector3Int(b.size.x / 2, b.size.y / 2, 0));

        // Size in tiles -> world units
        Vector3 cellSize = tilemap.layoutGrid.cellSize;
        float worldWidth  = (b.size.x + paddingTiles * 2f) * cellSize.x;
        float worldDepth  = (b.size.y + paddingTiles * 2f) * cellSize.y;

        // Plane sits on XZ, Y is up (Approach 2)
        plane.position = new Vector3(centerWorld.x, yOffset, centerWorld.z);

        // Scale plane (10x10 -> match width/depth)
        plane.localScale = new Vector3(worldWidth / UnityPlaneSize, 1f, worldDepth / UnityPlaneSize);
    }
}
