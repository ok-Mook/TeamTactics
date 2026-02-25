/*
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using System.Collections;


public class ModifiedPlayerController : MonoBehaviour
{
    InputAction selectAction;
    public Camera globalCam;
    public LayerMask layerMask;
    public float threshold = 0.5f;
    private bool isSelected = false;
    private GameObject selectedObj;
    public Tilemap tilemap;
    public Tilemap wallMap;
    public Tilemap overlayMap;
    public Tile overlayTile;
    private List<Vector3Int> validTiles = new();
    public LayerMask unitLayerMask;
    private bool playerTurn = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         selectAction = InputSystem.actions.FindAction("Interact");
         Debug.Log(selectAction != null ? $"Found action: {selectAction.name}" : "Interact action NOT found");
         HideTiles();
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerTurn) return;
        if(selectAction.WasPressedThisFrame()) {
            Vector3 worldClick = GetMouseWorldOnTilemapPlane();
            Debug.Log(worldClick);
            Debug.Log(tilemap.WorldToCell(worldClick));
            if(!isSelected)
            {
                HandleSelection();    
            } else if (isSelected)
            {
                HandleMovement();
            }
        }
    }
    
    
    private IEnumerator EnemyTurnCoroutine()
    {
        yield return new WaitForSeconds(0.25f);

        // TODO: pick an enemy, move 1 step toward player, or attack if adjacent
        // For now just end turn:
        playerTurn = true;
    }
        
    private Vector3 GetMouseWorldOnTilemapPlane()
    {
        Vector2 mouse = Mouse.current.position.ReadValue();
        Ray ray = globalCam.ScreenPointToRay(mouse);
    
        Plane p = new Plane(tilemap.transform.forward, tilemap.transform.position);
    
        if (p.Raycast(ray, out float enter))
            return ray.GetPoint(enter);
    
        return Vector3.zero;
    }


    // TODO : Be able to attack diagonally
    private void HandleMovement()
    {
        if (selectedObj == null) return;

        // Get world click on Z=0 plane
        Vector3 worldClick = GetMouseWorldOnTilemapPlane();
        Vector3Int targetCell = tilemap.WorldToCell(worldClick);

        // Must be in movement range
        if (!validTiles.Contains(targetCell))
        {
            Debug.Log("Tile Out Of Range");
            return;
        }
        
        // Attacker Select
        Unit attacker = selectedObj.GetComponent<Unit>();
        if (attacker == null) return;
        Vector3Int attackerCell = tilemap.WorldToCell(selectedObj.transform.position); // Home cell for calc
        
        // Get Center Tle
        Vector3 targetCenter = tilemap.GetCellCenterWorld(targetCell);
        targetCenter.z = selectedObj.transform.position.z;
        
        // Unit occupied tile?
        Collider2D hit = Physics2D.OverlapPoint((Vector2)targetCenter, unitLayerMask);
        
        
        if (hit != null && hit.gameObject != selectedObj)
        {
            Unit defender = hit.GetComponent<Unit>();
            if (defender != null && attacker.team != defender.team)
            {
                //
                // Movement Logic - If attacking from multiple tiles away - stop at tile BEFORE defender
                Vector3Int defenderCell = tilemap.WorldToCell(defender.transform.position);
                
                // Direction attacker -> defender
                Vector3Int delta = defenderCell - attackerCell;
                Vector3Int stepDir;
                
                if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                    stepDir = new Vector3Int((int)Mathf.Sign(delta.x), 0, 0);
                else
                    stepDir = new Vector3Int(0, (int)Mathf.Sign(delta.y), 0);
                
                // Adjacent cell to Defender
                Vector3Int stopCell = defenderCell - stepDir;
                
                // Move attacker to Adjacent cell. 
                Vector3 stopPos = tilemap.GetCellCenterWorld(stopCell);
                stopPos.z = attacker.transform.position.z;
                attacker.transform.position = stopPos;
            
                /* Debug
                Debug.Log($"Attacker: {attacker} -- attackerCell: {attackerCell}");
                Debug.Log($"Defender: {defender} -- defenderCell: {defenderCell}");
                Debug.Log($"stopCell: {stopCell} -- stopPos: {stopPos}");
                Debug */
                
                // Movement Logic - If attacking from multiple tiles away - stop at tile BEFORE defender
                //
                /*
                Debug.Log($"{attacker.name} attacks {defender.name}!");
                defender.TakeDamage(attacker.AttackDamage);

                HideTiles();
                isSelected = false;
                playerTurn = false;
                StartCoroutine(EnemyTurnCoroutine());
                return;
            }

            Debug.Log("Tile is occupied by friendly or invalid target.");
            return;
        }

        // Otherwise move
        selectedObj.transform.position = targetCenter;
        
        HideTiles();
        isSelected = false;
        playerTurn = false;
        StartCoroutine(EnemyTurnCoroutine());
        return;
    }



    private void HandleSelection()
    {
        Vector3 mouseInput = GetMouseWorldOnTilemapPlane();
        Vector2 mouse2D = new Vector2(mouseInput.x, mouseInput.y);

        // Mouse Select Unit
        Collider2D collider = Physics2D.OverlapPoint(mouse2D, layerMask);
        selectedObj = collider ? collider.gameObject : null;

        Debug.Log($"Click world: {mouseInput} | Selected: {(selectedObj ? selectedObj.name : "NONE")}");

        if (selectedObj != null)
        {
            Unit u = selectedObj.GetComponent<Unit>();
            if (u == null || u.team != Team.Player)
            {
                selectedObj = null;
                return;
            }

            // Unit Position
            Vector3Int currentCell = tilemap.WorldToCell(selectedObj.transform.position);
            FindPath(currentCell, u.MovementRange);

            isSelected = true;
            Debug.Log("John Testman selected");
        }
    }



    private void FindPath(Vector3Int currentCell, int moveRange)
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
            if(currentDist >= moveRange)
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
                if(tilemap.HasTile(tile) && !distanceSoFar.ContainsKey(tile) && !wallMap.HasTile(tile))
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
*/