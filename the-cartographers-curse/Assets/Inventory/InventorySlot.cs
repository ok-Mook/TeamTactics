using System;

[Serializable]
// Class to represent an inventory slot
public class InventorySlot
{
    public ItemData item;
    public int amount;
    
    public bool IsEmpty => item == null || amount <= 0;

    public void Clear()
    {
        item = null;
        amount = 0;
    }

    public bool CanStack(ItemData other)
    {
        return !IsEmpty && item == other && amount < item.maxStack;
    }

    public int SpaceLeft()
    {
        if (!IsEmpty) return 0;
        return Math.Max(0, item.maxStack - amount);
    }
}
