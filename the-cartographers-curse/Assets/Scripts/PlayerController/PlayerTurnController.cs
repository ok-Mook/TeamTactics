using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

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
	[SerializeField] private HealthUIController healthUI;
	[SerializeField] private InventoryToggleUI inventoryUI;

	private enum ActionMode { None, MainCombatMenu, ChooseMoveTarget, ChooseAbility, ChooseAttackTarget, ItemMenu }
	private ActionMode mode = ActionMode.None;
	private Vector3Int startCell;
	private Unit selectedUnit;
	private UnitAbility selectedAbility;
	private int currentTurn;
	private bool hasSelection = false;

	private Unit currentUnit;

	private void Awake()
	{
		interact = InputSystem.actions.FindAction("Interact");
		playerList = GameObject.Find("PlayerList");
		currentTurn = 1;
	}

	private void Start()
	{
		moveOverlay.HideTiles();
		ClearSelection();
		
		combatMenu.MovePressed += OnMovePressed;
		combatMenu.AbilitiesPressed += OnAbilitiesPressed;
		combatMenu.AbilitySelected += OnAbilitySelected;
		combatMenu.WaitPressed += OnWaitPressed;
		combatMenu.ItemsPressed += OnItemsPressed;
		//combatMenu.ItemsPressed += OnItemsPressed; TODO

		foreach(Transform t in playerList.transform)
		{
			t.GetComponent<Unit>().RefreshTurnResources();
		}
	}

    [System.Obsolete]
    private void Update()
	{  

		// check if a unit has an animation playing
		foreach(Transform t in playerList.transform)
		{
			if (t.GetComponent<Unit>().playingAnim) return;
		}
		// check if inventory open
		bool inventoryOpen = InventoryToggleUI.IsInventoryOpen;
		Debug.Log(inventoryOpen);

		// The "are you dead" check
		bool allDead = true;
		foreach(Transform t in playerList.transform)
		{
			var u = t.GetComponent<Unit>();
			if(u.IsAlive)
			{
				allDead = false;
			}
		}
		if (allDead)
		{
			SceneManager.LoadScene("TestGameOver");
		}

		// Done Turn Check
		bool allDone = true;
		foreach(Transform t in playerList.transform)
		{
			var u = t.GetComponent<Unit>();
			if (u.IsAlive && (!u.hasMoved || !u.hasActed))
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
				u.RefreshTurnResources();
			}
			ClearSelection();
			mode = ActionMode.None;
			selectedAbility = null;
			turnController.turn = Turn.Enemy;
			turnController.ProcessTeamStatusEffects(Team.Enemy); // Process Enemy Status Effects
		}

		// TEMP: disable turn blocking
		// if (turnController.turn == Turn.Enemy) {return;}

		if (inventoryOpen) return;

		// Right Click Exit
		if (Mouse.current.rightButton.wasPressedThisFrame)
		{
			CancelCurrentAction();
			return;
		}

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
			// TODO : Clicking elsewhere cancels / Click another unit -> Switch Selection / Click empty space -> Clear / Click selected unit again -> Keep Menu

			case ActionMode.MainCombatMenu:
				if (selectedUnit.hasActed && selectedUnit.hasMoved)
				{
					ClearSelection();
					combatMenu.HideMenu();
				}
				break;
			
			
			case ActionMode.ChooseMoveTarget:
				if (actionResolver.TryMove(selectedUnit, targetCell, moveOverlay))
				{
					moveOverlay.HideTiles();
					mode = ActionMode.MainCombatMenu;
					//combatMenu.PositionNearUnit(selectedUnit.transform, Camera.main);
					StartCoroutine(combatMenu.PositionNearUnit(selectedUnit.transform, 0.6f));
				}
				break;
			
			case ActionMode.ChooseAttackTarget:
				if (actionResolver.TryAttack(selectedUnit, selectedAbility, targetCell))
				{
					if (selectedUnit.actionsRemaining <= 0) selectedUnit.hasActed = true;
					selectedAbility = null;
					moveOverlay.HideTiles();
					mode = ActionMode.MainCombatMenu;
					//combatMenu.PositionNearUnit(selectedUnit.transform, Camera.main);
					StartCoroutine(combatMenu.PositionNearUnit(selectedUnit.transform, 0.4f));
				}
				break;
			
			case ActionMode.ItemMenu:
				// TODO : DisplayItemMenu();
				break;
		}
	}

	private void TrySelectUnit(Vector3 worldClick)
	{
		moveOverlay.HideTiles();
		selectedUnit = selector.TrySelectUnit(worldClick);
		if (selectedUnit == null)
		{
			Debug.Log($"Null Unit");
			healthUI.HideUI();
			combatMenu.HideMenu();
			return;
		}

		//Debug.Log($"Selected Unit {selectedUnit}");
		startCell = groundMap.WorldToCell(selectedUnit.transform.position);
		
		if(selectedUnit.Team == Team.Player)
		{
			// Draw player hp
			healthUI.SetPlayerHP(selectedUnit);

			// Set Combat Menu Mode
			mode = ActionMode.MainCombatMenu;

			// combatMenu.PositionNearUnit(selectedUnit.transform, Camera.main);
			StartCoroutine(combatMenu.PositionNearUnit(selectedUnit.transform, 0.0f));
			// Display Combat Menu
			combatMenu.DisplayMenu();
			hasSelection = true;
			
		} else if(selectedUnit.Team == Team.Enemy)
		{
			// Draw enemy hp
			healthUI.SetEnemyHP(selectedUnit);
			moveOverlay.FindPath(groundMap.WorldToCell(selectedUnit.gameObject.transform.position), 0, selectedUnit.AGI, occupancy.OccupiedCells, null);
			// Don't set selection to true, player can't move enemies
		}
		
	}

	private void ClearSelection()
	{
		hasSelection = false;
		selectedUnit = null;
		healthUI.HideUI();
		combatMenu.HideMenu();
	}
	
	private void OnMovePressed()
	{
		//Debug.Log($"startCell = {startCell}, unitCell = {groundMap.WorldToCell(selectedUnit.transform.position)}");
		if (!hasSelection || selectedUnit == null) return;
		if (selectedUnit.hasMoved)
		{
			Debug.Log($"{selectedUnit} has already moved this round.");
			return;
		}
		occupancy.Rebuild();
		
		combatMenu.HideMenu();
		int range = selectedUnit.movementRange;
		moveOverlay.FindPath(startCell, 0, range, occupancy.OccupiedCells, null);
		mode = ActionMode.ChooseMoveTarget;
		//Debug.Log($"ActionMode = {mode}");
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
		//Debug.Log($"ActionMode = {mode}");
	}

	private void OnAbilitySelected(UnitAbility ability) 
	{
		Vector3Int unitCell = groundMap.WorldToCell(selectedUnit.transform.position); // Update after potential movement.
		Debug.Log("Ability selected: " + ability.abilityName);
		selectedAbility = ability;
		mode = ActionMode.ChooseAttackTarget;
		combatMenu.HideMenu();
		moveOverlay.FindPath(unitCell, ability.minRange, ability.maxRange, occupancy.OccupiedCells, ability);	
	}
	
	private void OnWaitPressed() {
		if (!hasSelection || selectedUnit == null) return;

		selectedUnit.hasMoved = true;
		selectedUnit.hasActed = true;
		selectedUnit.hasWaited = true;
		selectedUnit.SetWaited();

		moveOverlay.HideTiles();

		selectedAbility = null;
		mode = ActionMode.None;

		ClearSelection();
	}
	
	private void OnItemsPressed()
	{
		inventoryUI.ToggleInventory();
	}

	private void CancelCurrentAction() {
		Debug.Log("Current Mode Before RC: " + mode);
		switch (mode)
		{
			case ActionMode.ChooseMoveTarget:
				moveOverlay.HideTiles();
				selectedAbility = null;

				mode = ActionMode.MainCombatMenu;

				combatMenu.DisplayMenu();
				break;
			case ActionMode.ChooseAttackTarget:
				moveOverlay.HideTiles();
				selectedAbility = null;

				mode = ActionMode.ChooseAbility;

				combatMenu.DisplayMenu();
				combatMenu.DisplayAbilitiesMenu();
				break;
			case ActionMode.ChooseAbility:
				moveOverlay.HideTiles();
				selectedAbility = null;

				mode = ActionMode.MainCombatMenu;

				combatMenu.DisplayMenu();				
				break;
			case ActionMode.ItemMenu:
				moveOverlay.HideTiles();
				selectedAbility = null;

				mode = ActionMode.MainCombatMenu;

				combatMenu.DisplayMenu();
				break;

			case ActionMode.MainCombatMenu:
				ClearSelection();
				mode = ActionMode.None;
				break;
		}
		Debug.Log("Current Mode After RC: " + mode);
	}

	public Unit GetSelectedUnit()
	{
		return selectedUnit;
	}
}