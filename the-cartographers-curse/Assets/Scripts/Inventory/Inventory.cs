using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Header("Grid Size")]
    public int columns = 6;
    public int rows = 4;

    public InventorySlot[] slots;

    public event Action OnChanged;

    private void Awake()
    {
        Debug.Log("Before slot declaration");
        slots = new InventorySlot[columns * rows];
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new InventorySlot();
        }
    }

    public bool TryAdd(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0) return false;

        // Fill existing stacks
        if (item.maxStack > 1)
        {
            for (int i = 0; i < slots.Length && amount > 0; i++)
            {
                if (slots[i].CanStack(item))
                {
                    int add = Mathf.Min(amount, slots[i].SpaceLeft());
                    slots[i].amount += add;
                    amount -= add;
                }
            }
        }

        // Put into empty slots
        for (int i = 0; i < slots.Length && amount > 0; i++)
        {
            if (slots[i].IsEmpty)
            {
                slots[i].item = item;
                int add = Mathf.Min(amount, item.maxStack);
                slots[i].amount = add;
                amount -= add;
            }
        }

        bool success = amount == 0;
        OnChanged?.Invoke();
        return success;
    }

    public void Swap(int a, int b)
    {
        if (a < 0 || b < 0 || a >= slots.Length || b >= slots.Length) return;

        (slots[a].item, slots[b].item) = (slots[b].item, slots[a].item);
        (slots[a].amount, slots[b].amount) = (slots[b].amount, slots[a].amount);

        OnChanged?.Invoke();
    }

    public void SetSlot(int index, ItemData item, int amount)
    {
        if (index < 0 || index >= slots.Length) return;

        if (item == null || amount <= 0)
            slots[index].Clear();
        else
        {
            slots[index].item = item;
            slots[index].amount = amount;
        }

        OnChanged?.Invoke();
    }

    public InventorySlot GetSlot(int index) => slots[index];

    public void UseItem(int index, Unit user, Unit target)
    {
        if (index < 0 || index >= slots.Length) return;
        if (user == null)
        {
            Debug.LogWarning("UseItem: user is null");
            return;
        }
        if (target == null)
        {
            Debug.LogWarning("UseItem: target is null");
            return;
        }

        InventorySlot slot = slots[index];
        if (slot.IsEmpty || slot.item == null) return;

        ItemData item = slot.item;
        if (item.useAbility == null) return;

        var ability = item.useAbility;

        Debug.Log("Using item " + item.displayName + " on " + target.name);

        if (ability.isHeal)
        {
            if (target.currentHP >= target.maxHP)
            {
                Debug.Log("Cannot use heal potion: HP is already full.");
                return;
            }
            bool healed = target.HealDamage(ability.damage);
            if (!healed) return;
        }
        else if (ability.isBuff)
        {
            Debug.Log("Before buff currentStr = " + target.currentStr);
            target.ApplyEffect(user, ability);
            Debug.Log("After buff currentStr = " + target.currentStr);
        }
        else
        {
            Debug.LogWarning("Unhandled item effect for " + item.displayName);
            return;
        }

        slot.amount--;

        if (slot.amount <= 0)
            slot.Clear();

        OnChanged?.Invoke();
    }
}
