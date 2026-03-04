using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class PlayerTurnController : MonoBehaviour
{
    private InputAction interact;

    [Header("Refs")]
    [SerializeField] private MouseWorld mouseWorld;
    [SerializeField] private UnitSelector selector;
    [SerializeField] private MoveRangeOverlay moveOverlay;
    [SerializeField] private MouseOverlay mouseOverlay;
    [SerializeField] private GridActionResolver actionResolver;
    [SerializeField] private GridOccupancy occupancy;
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private TurnController turnController;
    [SerializeField] private GameObject playerList;
    [SerializeField] private HealthUIController healthUI;

    [Header("Fallback Tuning (if Unit missing)")]
    [SerializeField, Min(1)] private int movementRange = 3;

    private bool hasSelection = false;
    private bool allMoved = true;
    private GameObject selectedObj;

    private void Awake()
    {
        interact = InputSystem.actions.FindAction("Interact");
    }

    private void Start()
    {
        moveOverlay.HideTiles();
        ClearSelection();
    }

    private void Update()
    {  
        allMoved = true;
        foreach(Transform unit in playerList.transform)
        {
            if(!unit.GetComponent<Unit>().hasMoved)
            {
                allMoved = false;
            }
        }
        if(allMoved)
        {
            foreach(Transform unit in playerList.transform)
            {
                unit.GetComponent<Unit>().hasMoved = false;
            }
            healthUI.HideUI();
            turnController.turn = Turn.Enemy;
        }

        if (turnController.turn == Turn.Enemy) return;
        if (interact == null || !interact.WasPressedThisFrame()) return;

        Vector3 worldClick = mouseWorld.GetMouseWorldOnTilemapPlane();


        // Always keep occupancy fresh before selection/range/action.
        occupancy.Rebuild();

        if (!hasSelection)
        {
            TrySelectUnit(worldClick);
            return;
        }

        TryAct(worldClick);
    }

    private void TrySelectUnit(Vector3 worldClick)
    {
        selectedObj = selector.TrySelectUnit(worldClick);
        if (selectedObj == null) return;

        Vector3Int startCell = groundMap.WorldToCell(selectedObj.transform.position);

        // Prefer Unit stat if present, fallback otherwise.
        int range = movementRange;
        Unit unit = selectedObj.GetComponent<Unit>();
        if (unit != null) range = unit.MovementRange;

        // Compute & draw range overlay (inRange + moveCells)
        moveOverlay.FindPath(startCell, range, occupancy.OccupiedCells);

        healthUI.HideUI();
        if(unit.Team == Team.Player)
        {
            // Draw player hp
            healthUI.SetPlayerHP(unit);

            hasSelection = true;
        } else if(unit.Team == Team.Enemy)
        {
            // Draw enemy hp
            healthUI.SetEnemyHP(unit);
            // Don't set selection to true, player can't move enemies
        }
        
    }

    private void TryAct(Vector3 worldClick)
    {
        Vector3Int targetCell = groundMap.WorldToCell(worldClick);
        
        // Can only act inside inRange [includes occupied enemy tiles]
        if (!moveOverlay.IsInRange(targetCell))
        {
            Debug.Log("Tile Out Of Range");
            return;
        }

        // Resolver decides move vs attack vs fail.
        bool acted = actionResolver.TryResolveMoveOrAttack(selectedObj, targetCell, moveOverlay);
        if (!acted) return;

        // Successful action ends selection and ends player turn.
        selectedObj.GetComponent<Unit>().hasMoved = true;
        moveOverlay.HideTiles();
        ClearSelection();

        
    }

    private void ClearSelection()
    {
        hasSelection = false;
        selectedObj = null;
    }

}