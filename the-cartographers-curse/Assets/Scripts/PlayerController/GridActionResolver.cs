using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Tilemaps;
using Combat;
using UnityEngine.SceneManagement;
using TMPro;
using System.Runtime.InteropServices.WindowsRuntime;
using PrimeTween;


// Validates and performs actions
public class GridActionResolver : MonoBehaviour
{
	private Vector3Int[] neighbors =
	{
		new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0), new Vector3Int(0, 1, 0),
		new Vector3Int(0, -1, 0), new Vector3Int(1, 1, 0), new Vector3Int(-1, 1, 0),
		new Vector3Int(1, -1, 0), new Vector3Int(-1, -1, 0)
	};
	
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private LayerMask unitLayerMask;
	[SerializeField] private CombatSystem Combat;
	[SerializeField] private HealthUIController healthUI;
	[SerializeField] private TurnController turnController;
	[SerializeField] private GlobalTurnController globalController;
	[SerializeField] private UnityEngine.UI.Image fade;

    // implement this a bit more professionally later
    private bool keyCollected = false;
	public bool lobbyStaircase = false;

	public bool unitMenu = false;


    // TODO : Should be able to Move AND Attack

    public void Start()
    {
        globalController = FindFirstObjectByType<GlobalTurnController>();
    }

    public bool TryMove(Unit unit, Vector3Int targetCell, MoveRangeOverlay moveOverlay, bool inLobby = false) {
		
		if (unit == null) return false;

		Vector3 targetCenter = tilemap.GetCellCenterWorld(targetCell);
		targetCenter.z = unit.transform.position.z;

		// Tile is out of range
		if (!moveOverlay.IsInRange(targetCell) && !inLobby)
		{
			Debug.Log("Tile Out Of Range");
			return false;
		}

		// Check everything on the tile
		Collider2D[] hits = Physics2D.OverlapPointAll((Vector2)targetCenter);

		Unit unitOnTile = null;
		Key keyOnTile = null;
		Staircase staircaseOnTile = null;
		WorldItem worldItemOnTile = null;
		TutorialPath tutorialPathOnTile = null;
		UnitMenu unitMenuOnTile = null;

		foreach (Collider2D hit in hits)
		{
			if (hit == null) continue;

			if (unitOnTile == null)
				unitOnTile = hit.GetComponent<Unit>();

			if (keyOnTile == null)
				keyOnTile = hit.GetComponent<Key>();

			if (staircaseOnTile == null)
				staircaseOnTile = hit.GetComponent<Staircase>();

			if (worldItemOnTile == null)
				worldItemOnTile = hit.GetComponent<WorldItem>();

			if (tutorialPathOnTile == null)
				tutorialPathOnTile = hit.GetComponent<TutorialPath>();

			if (unitMenuOnTile == null)
				unitMenuOnTile = hit.GetComponent<UnitMenu>();
		}

		// Block movement if another unit is there
		if (unitOnTile != null && unitOnTile != unit)
		{
			Debug.Log("Failed to move");
			return false;
		}

		// Staircase interaction
		if (staircaseOnTile != null)
		{
			return ValidateStaircase(staircaseOnTile, inLobby);
		}

		if (tutorialPathOnTile != null)
		{
			SceneManager.LoadScene("Tutorial Scene");
		}

		if (unitMenuOnTile != null)
		{
			unitMenu = true;
			return false;
		}
		// Move first
		unit.MoveTo(targetCell);
		unit.hasMoved = true;

		// Pick up key if present
		if (keyOnTile != null)
		{
			Debug.Log("Key found!");
			keyCollected = true;
			keyOnTile.collect();
		}

    	// Pick up item if present
    	if (worldItemOnTile != null)
    	{
			Debug.Log("I found a potion");
        	worldItemOnTile.TryPickUp(unit.Inventory);
    	}

    	return true;
	}
	
    public bool TryAttack(Unit unit, UnitAbility ability, Vector3Int targetCell)
    {
	    Unit attacker = unit;
	    Vector3 targetCenter = tilemap.GetCellCenterWorld(targetCell);
	    targetCenter.z = unit.transform.position.z;
	    Collider2D hit = Physics2D.OverlapPoint((Vector2)targetCenter, unitLayerMask);
	    if (hit == null) return false;
        Unit defender = hit.GetComponent<Unit>();

		if (defender == null) {
			Debug.Log("Tile is occupied by non-unit");
			return false;
		}
		
        if (!defender.IsAlive) { // If Defender dead -> can move
	        //Debug.Log("Stop! They're already dead!");
			// mover.MoveTo(targetCell); 
			return true;
		}
        
        if (defender != null && defender.IsAlive)
        {
            Vector3Int attackerCell = tilemap.WorldToCell(attacker.transform.position);
            Vector3Int defenderCell = tilemap.WorldToCell(defender.transform.position);
			
			if (ability == null)
			{
				Debug.LogWarning($"{attacker.name} has no attacks assigned.");
				return false;
			}
			
			if (ability.InRange(attackerCell, defenderCell, ability.maxRange))
			{
				StartCoroutine(attacker.AttackAnim(defenderCell));
				Tween.Delay(0.7f).OnComplete(() => AnimCombat(attacker, defender, ability));
				return true;
			}
			Debug.Log("Attacker is not in attack range.");
			return false;
        }
        
        Debug.Log("Tile occupied by non-interactable entity.");
        return false;
    }

	private void AnimCombat(Unit attacker, Unit defender, UnitAbility ability)
	{
		Combat.Resolve(attacker, defender, ability);
		if(!defender.IsAlive && defender.Team != attacker.Team)
		{
			StartCoroutine(attacker.AddExp(defender.expYield, healthUI));
		}
				
		attacker.actionsRemaining -= 1;
		if  (attacker.actionsRemaining <= 0) attacker.hasActed = true;
	}

	private bool ValidateStaircase(Staircase staircase, bool inLobby)
	{
		if(globalController.GlobalLevel == 5)
		{
			fade.gameObject.SetActive(true);
			Tween.Alpha(fade, endValue: 1, 0.5f).OnComplete(() => SceneManager.LoadScene(5));
		}
		// check if it has conditions in the first place
		if(staircase.needsKey)
		{
			if(!keyCollected)
			{
				return false;
			}
		}
		if(staircase.needsAllEnemiesDead)
		{
			if(!turnController.allEnemiesDead)
			{
				return false;
			}
		}
		
		if(inLobby)
		{
			lobbyStaircase = true;
			return false;
		}
		int currentSceneID = SceneManager.GetActiveScene().buildIndex;
		int rand;
		// to make sure you don't just load into the same scene you're in again
		while(true)
		{
			rand = Random.Range(2, 5);
			if(rand != currentSceneID)
			{
				break;
			}
		}
		globalController.GlobalLevel++;
		fade.gameObject.SetActive(true);
		Tween.Alpha(fade, endValue: 1, 0.5f).OnComplete(() => SceneManager.LoadScene(Random.Range(2,5)));
		return false;
	}
}

/* Melee Move Logic -- Shelved for now as moving first takes precedence. 
Vector3Int? bestStop = null;
int bestDist = int.MaxValue;

foreach (var d in neighbors)
{
	var candidate = defenderCell + d;
	if (!moveOverlay.IsMoveCell(candidate)) continue;

	int dist = Mathf.Abs(candidate.x - attackerCell.x) + Mathf.Abs(candidate.y - attackerCell.y);
	if (dist < bestDist)
	{
		bestDist = dist;
		bestStop = candidate;
	}
}

if (bestStop == null)
{
	Debug.Log("No reachable adjacent tile to attack from.");
	return false;
}

mover.MoveTo(bestStop.Value);
*/