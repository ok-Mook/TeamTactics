using UnityEngine;
using UnityEngine.Tilemaps;
using Combat;
using UnityEngine.SceneManagement;

public class GridActionResolver : MonoBehaviour {
	private Vector3Int[] neighbors =
	{
		new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0), new Vector3Int(0, 1, 0),
		new Vector3Int(0, -1, 0), new Vector3Int(1, 1, 0), new Vector3Int(-1, 1, 0),
		new Vector3Int(1, -1, 0), new Vector3Int(-1, -1, 0)
	};
	
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private LayerMask unitLayerMask;
	[SerializeField] private LayerMask raycastLayers;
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
			
			if (attack == null)
			{
				Debug.LogWarning($"{attacker.name} has no attacks assigned.");
				return false;
			}
			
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
            Combat.Resolve(attacker, defender, attack); // Default for now
            return true;
        }

        Debug.Log("Tile occupied by friendly or non-unit");
        return false;
    }

    public bool HasLineOfSight(Vector3Int from, Vector3Int to, int range, LayerMask raycastLayers)
    {
        Debug.DrawRay(transform.position, Vector2.down * range, Color.red);
        Vector2Int attacker = (Vector2Int)from;
        Vector2Int defender = (Vector2Int)to;
        RaycastHit2D hit = Physics2D.Raycast(attacker, defender, range, raycastLayers);
        if (hit != null) return true;
        return false;
    }
}