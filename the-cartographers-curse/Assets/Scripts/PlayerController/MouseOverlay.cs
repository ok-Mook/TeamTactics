using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MouseOverlay : MonoBehaviour
{
    [SerializeField] private Tilemap mouseOverlayMap;
    [SerializeField] private MouseWorld mouseWorld;
    [SerializeField] private Tile overlayTile;

    private void Update()
    {
        // For mouse overlay
        Vector3Int mouseOverCell = mouseOverlayMap.WorldToCell(mouseWorld.GetMouseWorldOnTilemapPlane());
        HideTiles();
        DisplayTile(mouseOverCell);
    }
    public void DisplayTile(Vector3Int pos) 
    {
        mouseOverlayMap.SetTile(pos, overlayTile);
    }
    public void HideTiles()
    {
        foreach (var pos in mouseOverlayMap.cellBounds.allPositionsWithin)
            mouseOverlayMap.SetTile(pos, null);
    }
}
