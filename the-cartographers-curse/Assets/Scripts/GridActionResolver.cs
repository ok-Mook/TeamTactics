using UnityEngine;
using UnityEngine.Tilemaps;

public class GridActionResolver : MonoBehaviour
{
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private Tilemap wallMap;
    [SerializeField] private LayerMask unitLayerMask;
    [SerializeField] private int attackDamage = 2;

    public bool TryResolveMoveOrAttack(GameObject selectedObj, Vector3Int targetCell)
    {
        if (selectedObj == null) return false;

        Vector3 targetCenter = groundMap.GetCellCenterWorld(targetCell);

        Collider2D hit = Physics2D.OverlapPoint(targetCenter, unitLayerMask);
        if (hit != null && hit.gameObject != selectedObj)
        {
            Unit attacker = selectedObj.GetComponent<Unit>();
            Unit defender = hit.GetComponent<Unit>();

            if (attacker != null && defender != null && attacker.team != defender.team)
            {
                defender.TakeDamage(attackDamage);
                return true; // action consumed
            }

            return false; // blocked by friendly/invalid
        }

        selectedObj.transform.position = targetCenter;
        return true;
    }
}