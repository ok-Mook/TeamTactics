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

    // implement this a bit more professionally later
    private bool keyCollected = false;
	public bool lobbyStaircase = false;


	// TODO : Should be able to Move AND Attack

	public bool TryMove(Unit unit, Vector3Int targetCell, MoveRangeOverlay moveOverlay, bool inLobby = false) {
		
		if (unit == null) return false;
		
		Vector3 targetCenter = tilemap.GetCellCenterWorld(targetCell);
		targetCenter.z = unit.transform.position.z;
		Collider2D hit = Physics2D.OverlapPoint((Vector2)targetCenter, unitLayerMask);
		
		// Tile is out of range
		if (!moveOverlay.IsInRange(targetCell) && !inLobby)
		{
			Debug.Log("Tile Out Of Range");
			return false;
		}
		
		// Empty tile -> move
		if (hit == null)
		{
			unit.MoveTo(targetCell);
			unit.hasMoved = true;
			return true;
		}

		// Tile contains key
		if (hit.GetComponent<Key>())
		{
			Debug.Log("Key found!");
			keyCollected = true;
			Key key = hit.GetComponent<Key>();
			key.collect();
			unit.MoveTo(targetCell);
			unit.hasMoved = true;
			return true;
		}
		
		// Is it a staircase? We must find out
		if (hit.GetComponent<Staircase>())
		{
			if (keyCollected || !hit.GetComponent<Staircase>().needsKey)
			{
				if(inLobby)
				{
					lobbyStaircase = true;
					return true;
				}
				SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
				
			}
			return true;
		}

		Debug.Log("Failed to move");
		return false;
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
	        if (ability.isHeal)
	        {
		        if (defender.HealDamage(ability.damage))
		        {
			        attacker.hasActed = true;
			        return true;
		        }
		        Debug.Log("Heal failed...");
		        return false;
	        }

	        if (ability.isBuff)
	        {
		        defender.ApplyEffect(attacker, ability);
		        attacker.hasActed = true;
		        return true;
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