using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MouseOverlay : MonoBehaviour
{
    [SerializeField] private Tilemap mouseOverlayMap;
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private MouseWorld mouseWorld;
    [SerializeField] private TileBase overlayTile;
    [SerializeField] private TileBase enemyOverlayTile;
    [SerializeField] private TileBase friendOverlayTile;
    [SerializeField] private LayerMask unitLayer;
    

    private void Update()
    {
        // For mouse overlay
        Vector3 world = mouseWorld.GetMouseWorldOnTilemapPlane();
        Vector3Int mouseOverCell = mouseOverlayMap.WorldToCell(world);
        HideTiles();
        bool overEnemy = IsEnemyAtCell(mouseOverCell);
        bool overFriend = IsFriendAtCell(mouseOverCell);
        mouseOverlayMap.SetTile(mouseOverCell,
            overEnemy ? enemyOverlayTile :
                overFriend ? friendOverlayTile :
                    overlayTile);
    }

    public void HideTiles()
    {
        foreach (var pos in mouseOverlayMap.cellBounds.allPositionsWithin)
            mouseOverlayMap.SetTile(pos, null);
    }

    private bool IsEnemyAtCell(Vector3Int cell)
    {
        Vector3 enemyCell = groundMap.GetCellCenterWorld(cell);
        Collider2D hit = Physics2D.OverlapPoint(enemyCell, unitLayer);
        if (hit == null) return false;
        Unit unit = hit.GetComponentInParent<Unit>();
        if (unit == null) return false;
        return unit.Team == Team.Enemy;
    }
    private bool IsFriendAtCell(Vector3Int cell)
    {
        Vector3 enemyCell = groundMap.GetCellCenterWorld(cell);
        Collider2D hit = Physics2D.OverlapPoint(enemyCell, unitLayer);
        if (hit == null) return false;
        Unit unit = hit.GetComponentInParent<Unit>();
        if (unit == null) return false;
        return unit.Team == Team.Player;
    }
}
