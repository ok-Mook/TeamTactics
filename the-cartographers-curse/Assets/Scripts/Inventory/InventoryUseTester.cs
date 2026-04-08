using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryUseTester : MonoBehaviour
{
    [SerializeField] private PlayerTurnController playerController;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            Unit selectedUnit = playerController.GetSelectedUnit();

            if (selectedUnit == null)
            {
                Debug.Log("No selected unit.");
                return;
            }

            if (selectedUnit.Inventory == null)
            {
                Debug.Log("Selected unit has no inventory.");
                return;
            }

            selectedUnit.Inventory.UseItem(0, selectedUnit, selectedUnit);
        }
    }
}
