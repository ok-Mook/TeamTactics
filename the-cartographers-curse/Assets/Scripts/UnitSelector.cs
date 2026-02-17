using UnityEngine;

public class UnitSelector : MonoBehaviour
{
    [SerializeField] private LayerMask selectableMask;

    public GameObject TrySelectPlayerUnit(Vector3 worldPoint)
    {
        Collider2D col = Physics2D.OverlapPoint(worldPoint, selectableMask);
        if (!col) return null;

        var unit = col.GetComponent<Unit>();
        if (unit == null) return null;
        if (unit.team != Team.Player) return null;

        return col.gameObject;
    }
}