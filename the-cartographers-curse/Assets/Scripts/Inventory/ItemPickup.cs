using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPickup : MonoBehaviour
{
    public ItemData itemData;
    public int amount = 1;

    private bool playerInRange = false;
    private Inventory inventory;

    private void Start()
    {
        GameObject inventoryObj = GameObject.Find("InventoryManager");
        if (inventoryObj != null)
        {
            inventory = inventoryObj.GetComponent<Inventory>();
        }
    }

    private void Update()
    {
        if (!playerInRange || inventory == null) return;

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            bool added = inventory.TryAdd(itemData, amount);

            if (added)
            {
                Debug.Log($"Picked up {amount} x {itemData.displayName}");
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Inventory full.");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
