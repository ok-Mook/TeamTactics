using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;

// Manages input & State machine - Decides action - Updates UI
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
	[SerializeField] private CombatMenu combatMenu;
    
    private enum ActionMode { None, MainCombatMenu, ChooseMoveTarget, ChooseAbility, ChooseAttackTarget, ItemMenu }
    private ActionMode mode = ActionMode.None;
    private Vector3Int startCell;
    private Unit selectedUnit;
	private UnitAbility selectedAbility;
    [SerializeField] private HealthUIController healthUI;

    private bool hasSelection = false;
    //private bool allMoved = true;
    //private bool allActed = true;
    //private bool allWaited = true;

    private void Awake()
    {
        interact = InputSystem.actions.FindAction("Interact");
    }

    private void Start()
    {
        moveOverlay.HideTiles();
        ClearSelection();
        
        combatMenu.MovePressed += OnMovePressed;
        combatMenu.AbilitiesPressed += OnAbilitiesPressed;
		combatMenu.AbilitySelected += OnAbilitySelected;
        combatMenu.WaitPressed += OnWaitPressed;
        //combatMenu.ItemsPressed += OnItemsPressed; TODO
    }

    private void Update()
    {  
        // Done Turn Check
        bool allDone = true;
        foreach(Transform t in playerList.transform)
        {
            var u = t.GetComponent<Unit>();
            if (!u.hasMoved || !u.hasActed)
            {
                allDone = false;
                break;
            }
        }
        if(allDone)
        {
            foreach(Transform t in playerList.transform)
            {
                var u = t.GetComponent<Unit>();
                u.hasMoved = false;
                u.hasActed = false;
            }
            healthUI.HideUI();
            turnController.turn = Turn.Enemy;
        }

        if (turnController.turn == Turn.Enemy) return;
        if (interact == null || !interact.WasPressedThisFrame()) return;

        // checks if any UI element handled the click.
        // UI Button : UI gets click → gameplay ignores
        // Tilemap : Gameplay handles click
        if (EventSystem.current.IsPointerOverGameObject()) return;
        
        // Always keep occupancy fresh before selection/range/action.
        occupancy.Rebuild();

        Vector3 worldClick = mouseWorld.GetMouseWorldOnTilemapPlane();
        Vector3Int targetCell = groundMap.WorldToCell(worldClick);
        
        if (!hasSelection)
        {
            TrySelectUnit(worldClick);
            return;
        }

        switch (mode)
        {
            // TODO Clicking elsewhere cancels 
            // Click another unit -> Switch Selection
            // Click empty space -> Clear
            // Click selected unit again -> Keep Menu
            case ActionMode.MainCombatMenu:
                if (selectedUnit.hasActed && selectedUnit.hasMoved)
                {
                    ClearSelection();
                    combatMenu.HideMenu();
                }
                break;
            
            // TODO Actions menu implementation
            
            case ActionMode.ChooseMoveTarget:
                if (actionResolver.TryMove(selectedUnit, targetCell, moveOverlay))
                {
                    moveOverlay.HideTiles();
                    mode = ActionMode.MainCombatMenu;
                    combatMenu.DisplayMenu();
                    combatMenu.PositionNearUnit(selectedUnit.transform, Camera.main);
                }
                break;
            
            case ActionMode.ChooseAttackTarget:
                if (actionResolver.TryAttack(selectedUnit, targetCell))
                {
                    mode = ActionMode.MainCombatMenu;
                    combatMenu.DisplayMenu();
                    combatMenu.PositionNearUnit(selectedUnit.transform, Camera.main);
                }
                break;
            
            case ActionMode.ItemMenu:
                // DisplayItemMenu();
                break;
        }
    }

    private void TrySelectUnit(Vector3 worldClick)
    {
        selectedUnit = selector.TrySelectUnit(worldClick);
        if (selectedUnit == null)
        {
            Debug.Log($"Null Unit");
            healthUI.HideUI();
			combatMenu.HideMenu();
			return;
		}

        Debug.Log($"Selected Unit {selectedUnit}");
        startCell = groundMap.WorldToCell(selectedUnit.transform.position);

        /*
        // Prefer Unit stat if present, fallback otherwise.
        int range = movementRange;
        Unit unit = selectedObj.GetComponent<Unit>();
        if (unit != null) range = unit.MovementRange;

        // Compute & draw range overlay (inRange + moveCells)
        moveOverlay.FindPath(startCell, range, occupancy.OccupiedCells);
        */
        
        if(selectedUnit.Team == Team.Player)
        {
            // Draw player hp
            healthUI.SetPlayerHP(selectedUnit);

			// Set Combat Menu Mode
            mode = ActionMode.MainCombatMenu;

			// Display Combat Menu
            combatMenu.DisplayMenu();
            // combatMenu.PositionNearUnit(selectedUnit.transform, Camera.main);
            combatMenu.PositionInCenter();
            hasSelection = true;
            
        } else if(selectedUnit.Team == Team.Enemy)
        {
            // Draw enemy hp
            healthUI.SetEnemyHP(selectedUnit);
            // Don't set selection to true, player can't move enemies
        }
        
    }

    private void ClearSelection()
    {
        hasSelection = false;
        selectedUnit = null;
		combatMenu.HideMenu();
    }
    
    private void OnMovePressed()
    {
        Debug.Log($"startCell = {startCell}, unitCell = {groundMap.WorldToCell(selectedUnit.transform.position)}");
        if (!hasSelection || selectedUnit == null) return;
        if (selectedUnit.hasMoved)
        {
            Debug.Log($"{selectedUnit} has already moved this round.");
            return;
        }
        occupancy.Rebuild();
        
        combatMenu.HideMenu();
        int range = selectedUnit.MovementRange;
        moveOverlay.FindPath(startCell, range, occupancy.OccupiedCells);
        mode = ActionMode.ChooseMoveTarget;
        Debug.Log($"ActionMode = {mode}");
    }
    
    private void OnAbilitiesPressed() {
        if (!hasSelection || selectedUnit == null) return;
        if (selectedUnit.hasActed)
        {
            Debug.Log($"{selectedUnit} has already acted this round.");
            return;
        }

        combatMenu.PopulateAbilities(selectedUnit);
        combatMenu.DisplayAbilitiesMenu();
        mode = ActionMode.ChooseAbility;
        Debug.Log($"ActionMode = {mode}");
        // DisplayAttackOverlay();
    }

	private void OnAbilitySelected(UnitAbility ability) {
		Debug.Log("Ability selected: " + ability.abilityName);
	}
    
    private void OnWaitPressed()
    {
        if (!hasSelection || selectedUnit == null) return;
        selectedUnit.hasMoved = true;
        selectedUnit.hasActed = true;
        moveOverlay.HideTiles();
        ClearSelection();
    }

    
    
    private void OnItemsPressed()
    {
        // TODO
    }
}