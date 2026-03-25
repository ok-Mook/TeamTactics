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
        // check if inventory open
        if (InventoryToggleUI.IsInventoryOpen) return;

        // For mouse overlay
        Vector3 world = mouseWorld.GetMouseWorldOnTilemapPlane();
        Vector3Int mouseOverCell = mouseOverlayMap.WorldToCell(world);
        
        HideTiles();
        TileBase tileToUse = overlayTile;
        Unit unit = getUnit(mouseOverCell);
        if (unit != null) 
        {
            if (unit.Team == Team.Player) {tileToUse = friendOverlayTile;}
            else if (unit.Team == Team.Enemy) {tileToUse = enemyOverlayTile;}
        }

        if (!groundMap.HasTile(mouseOverCell)) return;
        mouseOverlayMap.SetTile(mouseOverCell, tileToUse);
    }

    public void HideTiles()
    {
        foreach (var pos in mouseOverlayMap.cellBounds.allPositionsWithin)
            mouseOverlayMap.SetTile(pos, null);
    }
    
    private Unit getUnit (Vector3Int cell)
    {
        Vector3 enemyCell = groundMap.GetCellCenterWorld(cell);
        Collider2D hit = Physics2D.OverlapPoint(enemyCell, unitLayer);
        if (hit == null) return null;
        Unit unit = hit.GetComponentInParent<Unit>();
        if (unit == null) return null;
        return unit;
    }
}
