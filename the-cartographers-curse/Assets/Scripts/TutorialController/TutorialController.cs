using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System;
using System.Numerics;
using UnityEngine.SceneManagement;

public class TutorialController : MonoBehaviour
{
    private InputAction interact;
    private InputAction lobby;
    private Queue<string> sentences;
    [SerializeField] private DialogueTrigger dialogueTrigger;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private UnityEngine.UI.Button continueButton;
    [SerializeField] private Tilemap tutorialMap;
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private Tile highlightTile;
    [SerializeField] private GridActionResolver actionResolver;
    [SerializeField] private MouseWorld mouseWorld;
    [SerializeField] private MoveRangeOverlay moveOverlay;
    [SerializeField] private UnitSelector selector;
    [SerializeField] private CombatMenu combatMenu;
	[SerializeField] private HealthUIController healthUI;
    [SerializeField] private GridOccupancy occupancy;
    [SerializeField] private Unit player;
    [SerializeField] private Unit enemy;
    [SerializeField] private InventoryToggleUI inventoryUI;

    private UnitAbility selectedAbility;
    private Vector3Int startCell;
    private enum ActionMode { None, MainCombatMenu, ChooseMoveTarget, ChooseAbility, ChooseAttackTarget, ItemMenu }
	private ActionMode mode = ActionMode.None;

    private Unit selectedUnit;
    private bool hasSelection = false;
    private bool pressedThisFrame = false;

    // the humble event flags
    public bool[] flags = new bool[5];

    public int textID = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interact = InputSystem.actions.FindAction("Interact");
        lobby = InputSystem.actions.FindAction("SwitchToLobby");
        sentences = new Queue<string>();
        dialogueTrigger.TriggerDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        // first selection event
        if(textID == 2)
        {
            continueButton.interactable = false;
            TutorialSelect(new Vector3Int(-2, 4, 0), false);
            if(pressedThisFrame)
            {
                dialogueTrigger.TriggerDialogue();
            }
            pressedThisFrame = false;
        }

        // move selection event
        if(textID == 3)
        {
            combatMenu.MovePressed += OnMovePressed;
            if(pressedThisFrame)
            {
                dialogueTrigger.TriggerDialogue();
                continueButton.interactable = true;
            }
            pressedThisFrame = false;
        }

        // movement event
        if(textID == 5)
        {
            continueButton.interactable = false;
            TutorialMove(new Vector3Int(-2, 1, 0));
            if(pressedThisFrame)
            {
                dialogueTrigger.TriggerDialogue();
                continueButton.interactable = true;
            }
            pressedThisFrame = false;
        }

        // end turn event and move enemy
        if(textID == 8)
        {
            continueButton.interactable = false;
            combatMenu.WaitPressed += OnWaitPressed;
            if(pressedThisFrame)
            {
                dialogueTrigger.TriggerDialogue();
                StartCoroutine(MoveEnemy(new Vector3Int(-1,-2,0), false));
            }
            pressedThisFrame = false;
        }

        // move and attack enemy
        if(textID == 10)
        {
            continueButton.interactable = false;
            combatMenu.WaitPressed -= OnWaitPressed;
            if(flags[1] == false) TutorialSelect(new Vector3Int(-2, 1, 0), false);
            if(flags[2] == true) TutorialMove(new Vector3Int(-1, -1, 0));

            if(pressedThisFrame && flags[1] == false)
            {
                flags[1] = true;
            } else if(pressedThisFrame && flags[2] == false)
            {
                flags[2] = true;
            } else if(pressedThisFrame && flags[3] == false)
            {
                dialogueTrigger.TriggerDialogue();
                Array.Fill(flags, false);
            }
            pressedThisFrame = false;
        } 

        // attack event
        if(textID == 11)
        {
            combatMenu.AbilitiesPressed += OnAbilitiesPressed;
            if(pressedThisFrame)
            {
                dialogueTrigger.TriggerDialogue();
            }
            pressedThisFrame = false;
        }

        if(textID == 12)
        {
            combatMenu.AbilitySelected += OnAbilitySelected;
            if(pressedThisFrame)
            {
                dialogueTrigger.TriggerDialogue();
            }
            pressedThisFrame = false;
        }

        if(textID == 13)
        {
            TutorialSelect(new Vector3Int(-1, -2, 0), true);
            if(pressedThisFrame)
            {
                dialogueTrigger.TriggerDialogue();
            }
            pressedThisFrame = false;
        }

        if(textID == 14)
        {
            combatMenu.WaitPressed += OnWaitPressed;
            if(pressedThisFrame)
            {
                dialogueTrigger.TriggerDialogue();
                StartCoroutine(MoveEnemy(new Vector3Int(-1,-1,0), true));
            }
            pressedThisFrame = false;
        }

        if(textID == 16)
        {
            continueButton.interactable = false;
            combatMenu.WaitPressed -= OnWaitPressed;
            combatMenu.MovePressed -= OnMovePressed;
            if(flags[0] == false) TutorialSelect(new Vector3Int(-1,-1,0), false);
            if(flags[2] == true) TutorialSelect(new Vector3Int(-1, -2, 0), true);


            if(pressedThisFrame && flags[0] == false)
            {
                flags[0] = true;
            } else if(pressedThisFrame && flags[1] == false)
            {
                flags[1] = true;
            }else if(pressedThisFrame && flags[2] == false)
            {
                flags[2] = true;
            }else if(pressedThisFrame && flags[3] == false)
            {
                StartCoroutine(delayDialogueTrigger(9.5f));
                Array.Fill(flags, false);
            }
            pressedThisFrame = false;
        }

        if(textID == 19)
        {
            continueButton.interactable = false;
            if(healthUI.GetPDown())
            {
                dialogueTrigger.TriggerDialogue();
                continueButton.interactable = true;
            }
        }

        if(textID == 23)
        {
            continueButton.interactable = false;
            combatMenu.WaitPressed += OnWaitPressed;
            if(flags[0] == true && flags[1] == false) TutorialSelect(new Vector3Int(-1,-1,0), false);
            if(flags[2] == true) TutorialMove(new Vector3Int(3, -1, 0));

            if(pressedThisFrame && flags[0] == false)
            {
                Debug.Log("Waited");
                player.RefreshTurnResources();
                flags[0] = true;
            } else if(pressedThisFrame && flags[1] == false)
            {
                Debug.Log("Selected");
                combatMenu.MovePressed += OnMovePressed;
                flags[1] = true;
            } else if(pressedThisFrame && flags[2] == false)
            {
                Debug.Log("Open Move");
                flags[2] = true;
            }
            else if(pressedThisFrame && flags[3] == false)
            {
                Debug.Log("Moved");
                dialogueTrigger.TriggerDialogue();
                Array.Fill(flags, false);
            }
            pressedThisFrame = false;
        }

        if(textID == 24)
        {
            combatMenu.WaitPressed -= OnWaitPressed;
            combatMenu.AbilitiesPressed -= OnAbilitiesPressed;
            combatMenu.ItemsPressed += OnItemsPressed;
            if(pressedThisFrame)
            {
                continueButton.interactable = true;
                dialogueTrigger.TriggerDialogue();
            }
            pressedThisFrame = false;
        }

        if(textID == 30)
        {
            continueButton.interactable = false;
        }

        if(lobby.WasPressedThisFrame())
        {
            SceneManager.LoadScene("Lobby Scene");
        }

    }

    private void TutorialSelect(Vector3Int targetTile, bool isAttack)
    {
        tutorialMap.SetTile(targetTile, highlightTile);
        if(interact.WasPressedThisFrame())
        {
            UnityEngine.Vector3 worldClick = mouseWorld.GetMouseWorldOnTilemapPlane();
		    Vector3Int targetCell = groundMap.WorldToCell(worldClick);
            if(targetCell == targetTile) 
            {
                pressedThisFrame = true;
                tutorialMap.SetTile(targetTile, null);
                if(isAttack)
                {
                    TryAttackUnit(targetCell);
                } else {
                    TrySelectUnit(worldClick);
                }
            }
        }
    }

    private void TutorialMove(Vector3Int targetTile)
    {
        tutorialMap.SetTile(targetTile, highlightTile);
        if(interact.WasPressedThisFrame())
        {
            UnityEngine.Vector3 worldClick = mouseWorld.GetMouseWorldOnTilemapPlane();
		    Vector3Int targetCell = groundMap.WorldToCell(worldClick);
            if(targetCell == targetTile) 
            {
                tutorialMap.SetTile(targetTile, null);
                actionResolver.TryMove(selectedUnit, targetCell, moveOverlay);
                moveOverlay.HideTiles();
				mode = ActionMode.MainCombatMenu;
				combatMenu.DisplayMenu();
				StartCoroutine(combatMenu.PositionNearUnit(selectedUnit.transform, 0.6f));
                pressedThisFrame = true;

            }
        }
    }

    public void AdvanceDialogue(Dialogue tutorial)
    {
        dialogueText.text = tutorial.tutorialDialogue[textID];
        textID += 1;
    }

    private void TrySelectUnit(UnityEngine.Vector3 worldClick)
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

			// Display Combat Menu
			combatMenu.DisplayMenu();
			// combatMenu.PositionNearUnit(selectedUnit.transform, Camera.main);
			StartCoroutine(combatMenu.PositionNearUnit(selectedUnit.transform, 0.0f));
			hasSelection = true;
			
		} else if(selectedUnit.Team == Team.Enemy)
		{
			// Draw enemy hp
			healthUI.SetEnemyHP(selectedUnit);
			moveOverlay.FindPath(groundMap.WorldToCell(selectedUnit.gameObject.transform.position), 0, selectedUnit.AGI, occupancy.OccupiedCells, null);
			// Don't set selection to true, player can't move enemies
		}
		
	}

    private void TryAttackUnit(Vector3Int pos)
    {
        actionResolver.TryAttack(player, selectedAbility, pos);
        if (selectedUnit.actionsRemaining <= 0) selectedUnit.hasActed = true;
		selectedAbility = null;
		moveOverlay.HideTiles();
		mode = ActionMode.MainCombatMenu;
		combatMenu.DisplayMenu();
		//combatMenu.PositionNearUnit(selectedUnit.transform, Camera.main);
		StartCoroutine(combatMenu.PositionNearUnit(selectedUnit.transform, 0.6f));
    }

    // these are all just copied over from PlayerTurnController and tweaked slightly
    // could I have been smarter about reimplementing them more efficiently? Probably. Do I care? not really
    private void OnMovePressed()
	{
		//Debug.Log($"startCell = {startCell}, unitCell = {groundMap.WorldToCell(selectedUnit.transform.position)}");
		if (!hasSelection || selectedUnit == null) return;
		if (selectedUnit.hasMoved)
		{
			Debug.Log($"{selectedUnit} has already moved this round.");
			return;
		}
        pressedThisFrame = true;
		occupancy.Rebuild();
		
		combatMenu.HideMenu();
		int range = selectedUnit.movementRange;
		moveOverlay.FindPath(startCell, 0, range, occupancy.OccupiedCells, null);
		mode = ActionMode.ChooseMoveTarget;
		//Debug.Log($"ActionMode = {mode}");
	}

    private void OnWaitPressed() {
        pressedThisFrame = true;
		if (!hasSelection || selectedUnit == null) return;
		selectedUnit.hasMoved = true;
		selectedUnit.hasActed = true;
		selectedUnit.hasWaited = true;
		selectedUnit.SetWaited();
		moveOverlay.HideTiles();
		ClearSelection();
	}

    private void OnAbilitiesPressed() {
        pressedThisFrame = true;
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
        pressedThisFrame = true;
		Vector3Int unitCell = groundMap.WorldToCell(selectedUnit.transform.position); // Update after potential movement.
		Debug.Log("Ability selected: " + ability.abilityName);
		selectedAbility = ability;
		mode = ActionMode.ChooseAttackTarget;
		combatMenu.HideMenu();
		moveOverlay.FindPath(unitCell, ability.minRange, ability.maxRange, occupancy.OccupiedCells, ability);	
	}

    private void ClearSelection()
	{
		hasSelection = false;
		selectedUnit = null;
		healthUI.HideUI();
		combatMenu.HideMenu();
	}

    private IEnumerator MoveEnemy(Vector3Int pos, bool isAttack)
    {
        player.RefreshTurnResources();
        Transform enemyTransform = enemy.GameObject().transform;
        moveOverlay.FindPath(groundMap.WorldToCell(enemyTransform.position), 0, enemy.AGI, occupancy.OccupiedCells, null);
        yield return new WaitForSeconds(1.0f);
        if(!isAttack)
        {
            enemy.MoveTo(new Vector3Int(-1, -2, 0));
        } else
        {
            actionResolver.TryAttack(enemy, enemy.Abilities[0], pos);
        }
        yield return new WaitForSeconds(1.0f);
        moveOverlay.HideTiles();
        continueButton.interactable = true;
        
    }

    private IEnumerator delayDialogueTrigger(float time)
    {
        yield return new WaitForSeconds(time);
        continueButton.interactable = true;
        dialogueTrigger.TriggerDialogue();
    }

    private void OnItemsPressed()
	{
        pressedThisFrame = true;
		player.HealDamage(3);
	}

    public Unit GetSelectedUnit()
    {
        return player;
    }
}
