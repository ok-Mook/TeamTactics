using UnityEngine;

public class UnitSelector : MonoBehaviour
{
    [SerializeField] private LayerMask selectableMask;

    public GameObject TrySelectPlayerUnit(Vector3 worldClick)
    {
        var hit = Physics2D.OverlapPoint((Vector2)worldClick, selectableMask);
        if (!hit) return null;

        // Player-only selection
        Unit unit = hit.GetComponent<Unit>();
        if (unit == null || unit.Team != Team.Player || unit.hasMoved) return null;

        return hit.gameObject;
    }
}