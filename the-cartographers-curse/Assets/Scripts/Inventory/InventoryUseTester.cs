using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryUseTester : MonoBehaviour
{
    [SerializeField] private PlayerTurnController playerController;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            Debug.Log("H pressed");

            if (playerController == null)
            {
                Debug.LogError("playerController is NULL");
                return;
            }

            Unit selectedUnit = playerController.GetSelectedUnit();

            if (selectedUnit == null)
            {
                Debug.LogWarning("No selected unit.");
                return;
            }

            Debug.Log("Selected unit: " + selectedUnit.name);

            if (selectedUnit.Inventory == null)
            {
                Debug.LogError("Selected unit has no inventory.");
                return;
            }

            InventorySlot slot0 = selectedUnit.Inventory.GetSlot(0);

            if (slot0 == null || slot0.IsEmpty)
            {
                Debug.LogWarning("Slot 0 is empty.");
                return;
            }

            Debug.Log("Slot 0 item: " + slot0.item.displayName);

            selectedUnit.Inventory.UseItem(0, selectedUnit, selectedUnit);
            Debug.Log("UseItem called");
        }
    }
}
