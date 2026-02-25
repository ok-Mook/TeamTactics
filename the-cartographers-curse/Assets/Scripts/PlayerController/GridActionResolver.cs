using UnityEngine;
using UnityEngine.Tilemaps;
using Combat;
using UnityEngine.SceneManagement;

public class GridActionResolver : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private LayerMask unitLayerMask;
	[SerializeField] private DamageType damageType;
	[SerializeField] private CombatSystem Combat;

    // implement this a bit more professionally later
    private bool keyCollected = false;

    public bool TryResolveMoveOrAttack(GameObject selectedObj, Vector3Int targetCell, MoveRangeOverlay moveOverlay)
    {
        if (selectedObj == null) return false;

        var mover = selectedObj.GetComponent<IMovable>();
        if (mover == null) return false;
        if (!mover.CanMove) return false;

        Unit attacker = selectedObj.GetComponent<Unit>();
        if (attacker == null) return false;

        Vector3 targetCenter = tilemap.GetCellCenterWorld(targetCell);
        targetCenter.z = selectedObj.transform.position.z;

        Collider2D hit = Physics2D.OverlapPoint((Vector2)targetCenter, unitLayerMask);

        // Empty tile -> move
        if (hit == null || hit.gameObject == selectedObj)
        {
            mover.MoveTo(targetCell);
            return true;
        }

        if (hit.GetComponent<Key>())
        {
            Debug.Log("Key found!");
            keyCollected = true;
            Key key = hit.GetComponent<Key>();
            key.collect();
            mover.MoveTo(targetCell);
            return true;
        }
        // Is it a staircase? We must find out
        if (hit.GetComponent<Staircase>())
        {
            if (keyCollected)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);   
            }
        }

        // Occupied -> attack if enemy unit
        Unit defender = hit.GetComponent<Unit>();

		if (defender == null) {
			Debug.Log("Tile is occupied by non-unit");
			return false;
		}
		
        if (!defender.IsAlive) { // If Defender dead -> can move
			mover.MoveTo(targetCell); 
			return true;
		}
        
        if (defender != null && defender.Team != attacker.Team && defender.IsAlive)
        {
            Vector3Int attackerCell = tilemap.WorldToCell(attacker.transform.position);
            Vector3Int defenderCell = tilemap.WorldToCell(defender.transform.position);
			AttackData attack = attacker.DefaultAttack;
			
			// Ranged Attack
			if (attack.isRanged) {
				if (attack.InRange(attackerCell, defenderCell, attack.maxRange))
				{
					Combat.Resolve(attacker, defender, attack);
					Debug.Log($"Attacker attacked from {attackerCell} to {defenderCell} and did {attack.attackDamage} damage.");
					return true;
				}
				else
				{
					Debug.Log("Attacker is not in attack range.");
					return false;
				}
			}

			// Melee Attack
            Vector3Int delta = defenderCell - attackerCell;
            Vector3Int stepDir;

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                stepDir = new Vector3Int((int)Mathf.Sign(delta.x), 0, 0);
            else
                stepDir = new Vector3Int(0, (int)Mathf.Sign(delta.y), 0);

            Vector3Int stopCell = defenderCell - stepDir;

            if (!moveOverlay.IsMoveCell(stopCell))
            {
                Debug.Log("No reachable adjacent tile to attack from.");
                return false;
            }

            mover.MoveTo(stopCell);
            
            Combat.Resolve(attacker, defender, attack); // Default for now
            return true;
        }

        Debug.Log("Tile occupied by friendly or non-unit");
        return false;
    }
}