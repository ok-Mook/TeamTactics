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
        return !IsEmpty
            && item == other
            && item.maxStack > 1
            && amount < item.maxStack;
    }

    public int SpaceLeft()
    {
        return (IsEmpty || item == null) ? 0 : Math.Max(0, item.maxStack - amount);
    }
}
