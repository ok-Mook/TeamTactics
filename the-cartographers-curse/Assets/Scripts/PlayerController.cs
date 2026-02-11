using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour
{
    InputAction selectAction;
    public Camera globalCam;
    public LayerMask layerMask;
    public float threshold = 0.5f;
    private bool isSelected = false;
    private GameObject selectedObj;
    public Tilemap tilemap;
    public Tilemap overlayMap;
    public Tile overlayTile;
    public int movementRange;
    private List<Vector3Int> validTiles = new();
    public int attackDamage = 2;
    public LayerMask unitLayerMask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectAction = InputSystem.actions.FindAction("Interact");
        HideTiles();
    }

    // Update is called once per frame
    void Update()
    {
        if(selectAction.WasPressedThisFrame()) {
            Debug.Log("Mouse clicked");
            Debug.Log(globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
            Debug.Log(tilemap.WorldToCell(globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue())));
            if(!isSelected)
            {
                HandleSelection();    
            } else if (isSelected)
            {
                HandleMovement();
            }
        }
    }

    private void HandleMovement()
    {
        if(selectedObj == null) { return; }
        Vector3Int selectedCell = tilemap.WorldToCell(globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
        bool tileInRange = false;
        for(int i = 0; i < validTiles.Count; i++)
        {
            Debug.Log("Tile: " + validTiles[i]);
            if(validTiles[i] == selectedCell) tileInRange = true;
        }
        Vector3 endPosition = globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        if(Vector2.Distance(endPosition, selectedObj.transform.position) > threshold && tileInRange)
        {
            // TODO: BFS traverse for nearby tiles to move to
            selectedObj.transform.position = tilemap.CellToWorld(selectedCell);
            HideTiles();
            isSelected = false;
        } else
        {
            Debug.Log("Tile Out Of Range");
        }
    }

    private void HandleSelection()
    {
        Vector3 mouseInput = globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseInput.z = 0f;
        Collider2D collider = Physics2D.OverlapPoint(mouseInput, layerMask);
        selectedObj = collider == null ? null : collider.gameObject;
        Vector3Int currentCell = tilemap.WorldToCell(globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
        if(selectedObj != null)
        {
            Debug.Log("current cell: " + currentCell);
            FindPath(currentCell);
            isSelected = true;
            Debug.Log("Guy selected");            
        }
    }

    private void FindPath(Vector3Int currentCell)
    {
        validTiles.Clear();
        Queue<Vector3Int> queue = new();
        Dictionary<Vector3Int, int> distanceSoFar = new Dictionary<Vector3Int, int>();

        queue.Enqueue(currentCell);
        distanceSoFar.Add(currentCell, 0);
        validTiles.Add(currentCell);
        while(queue.Count > 0)
        {
            Vector3Int current = queue.Dequeue();
            int currentDist = distanceSoFar[current];
            if(currentDist >= movementRange)
            {
                continue;
            }
            Vector3Int[] adjacent =
            {
                current + Vector3Int.up,
                current + Vector3Int.down,
                current + Vector3Int.left,
                current + Vector3Int.right
            };

            foreach(Vector3Int tile in adjacent)
            {
                if(tilemap.HasTile(tile) && !distanceSoFar.ContainsKey(tile))
                {
                    distanceSoFar.Add(tile, currentDist + 1);
                    queue.Enqueue(tile);
                    validTiles.Add(tile);
                    overlayMap.SetTile(tile, overlayTile);
                }
            }
        }
    }

    // Function to hide all overlay tiles
    private void HideTiles()
    {
        foreach(var tile in overlayMap.cellBounds.allPositionsWithin)
        {
            overlayMap.SetTile(tile, null);
        }
    }
}
