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
    public Tilemap overlayMap;
    public Tile overlayTile;

    public int movementRange;
    private List<Vector3Int> validTiles = new();
    public int attackDamage = 2;
    public LayerMask unitLayerMask;
    private bool playerTurn = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectAction = InputSystem.actions.FindAction("Interact");
        HideTiles();
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerTurn) return;
        if(selectAction.WasPressedThisFrame()) {
            Vector3 worldClick = GetMouseWorldOnZ0();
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
    
    private Vector3 GetMouseWorldOnZ0()
    {
        Vector2 mouse = Mouse.current.position.ReadValue();
        Vector3 screen = new Vector3(mouse.x, mouse.y, -globalCam.transform.position.z);
        Vector3 world = globalCam.ScreenToWorldPoint(screen);
        world.z = 0f;
        return world;
    }

    
    private void HandleMovement()
    {
        if (selectedObj == null) return;

        // Get world click on Z=0 plane
        Vector3 worldClick = GetMouseWorldOnZ0();
        Vector3Int targetCell = tilemap.WorldToCell(worldClick);

        // Must be in movement range
        if (!validTiles.Contains(targetCell))
        {
            Debug.Log("Tile Out Of Range");
            return;
        }

        // Get center of tile
        Vector3 targetCenter = tilemap.GetCellCenterWorld(targetCell);

        // Unit occupied tile?
        Collider2D hit = Physics2D.OverlapPoint(targetCenter, unitLayerMask);

        if (hit != null && hit.gameObject != selectedObj)
        {
            Unit attacker = selectedObj.GetComponent<Unit>();
            Unit defender = hit.GetComponent<Unit>();

            if (attacker != null && defender != null && attacker.team != defender.team)
            {
                Debug.Log($"{attacker.name} attacks {defender.name}!");
                defender.TakeDamage(attackDamage);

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
    }



    private void HandleSelection()
    {
        Vector3 mouseInput = GetMouseWorldOnZ0();

        // Mouse Select Unit
        Collider2D collider = Physics2D.OverlapPoint(mouseInput, layerMask);
        selectedObj = collider ? collider.gameObject : null;

        Debug.Log(selectedObj ? $"Selected: {selectedObj.name}" : "Selected: NONE");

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
            FindPath(currentCell);

            isSelected = true;
            Debug.Log("John Testman selected");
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
