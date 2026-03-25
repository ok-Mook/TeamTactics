using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Tilemaps;
using Combat;
using UnityEngine.SceneManagement;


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
	[SerializeField] private Inventory inventory;

    // implement this a bit more professionally later
    private bool keyCollected = false;


	// TODO : Should be able to Move AND Attack

	public bool TryMove(Unit unit, Vector3Int targetCell, MoveRangeOverlay moveOverlay)
	{
		if (unit == null) return false;

		Vector3 targetCenter = tilemap.GetCellCenterWorld(targetCell);
		targetCenter.z = unit.transform.position.z;

		// Tile is out of range
		if (!moveOverlay.IsInRange(targetCell))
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
			if (keyCollected || !staircaseOnTile.needsKey)
			{
				SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
			}
			return true;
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
        	worldItemOnTile.TryPickUp(inventory);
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
	        Debug.Log("Stop! They're already dead!");
			// mover.MoveTo(targetCell); 
			return true;
		}
        
        if (defender != null && defender.Team != attacker.Team && defender.IsAlive)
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
				Combat.Resolve(attacker, defender, ability);
				// add exp if killed
				if(!defender.IsAlive)
				{
					attacker.currExp += defender.expYield;
					if(attacker.currExp >= attacker.maxExp)
					{
						attacker.LevelUp();
					}
				}
				attacker.hasActed = true;
				return true;
			}
			else
			{
				Debug.Log("Attacker is not in attack range.");
				return false;
			}
        }

        if (defender != null && defender.Team == attacker.Team && defender.IsAlive)
        {
	        if (ability.IsHeal)
	        {
		        if (defender.HealDamage(ability.damage))
		        {
			        attacker.hasActed = true;
			        return true;
		        }
		        Debug.Log("Heal failed...");
		        return false;
	        }
	        
	        Debug.Log("Ability is not a buff / healing spell...");
	        return false;
	        
        }
        Debug.Log("Tile occupied non-unit");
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