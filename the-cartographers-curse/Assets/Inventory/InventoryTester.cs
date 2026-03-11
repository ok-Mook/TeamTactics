using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryTester : MonoBehaviour
{
    public Inventory inventory;
    public ItemData testItem;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
        {
            inventory.TryAdd(testItem, 1);
            Debug.Log("Added test item to inventory.");
        }
    }
}
