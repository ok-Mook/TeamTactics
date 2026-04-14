using UnityEngine;

public class UnitSelector : MonoBehaviour
{
    [SerializeField] private LayerMask selectableMask;
    
    public Unit TrySelectUnit(Vector3 worldClick)
    {
        var hit = Physics2D.OverlapPoint((Vector2)worldClick, selectableMask);
        if (!hit)
        {
            Debug.Log("No collider hit at click point.");
            return null;
        }

        Debug.Log("Hit object: " + hit.name);

        Unit unit = hit.GetComponentInParent<Unit>();
        if (unit == null)
        {
            Debug.Log("No Unit found in parent chain.");
            return null;
        }

        if (unit.hasWaited)
        {
            Debug.Log(unit.name + " has already waited.");
            return null;
        }

        Debug.Log("Selected unit: " + unit.name);
        return unit;
    }
}
