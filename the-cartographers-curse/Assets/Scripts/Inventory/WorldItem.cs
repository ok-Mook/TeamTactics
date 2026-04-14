using UnityEngine;

public class WorldItem : MonoBehaviour
{
    public ItemData itemData;
    public int amount = 1;

    public bool TryPickUp(Inventory inventory)
    {
        if (inventory == null || itemData == null) {
            Debug.Log("Inventory or item data is null");
            return false;
        }

        bool added = inventory.TryAdd(itemData, amount);

        if (added)
        {
            Debug.Log($"Picked up {amount} x {itemData.displayName}");
            Destroy(gameObject);
            return true;
        }

        Debug.Log("Inventory full.");
        return false;
    }
}
