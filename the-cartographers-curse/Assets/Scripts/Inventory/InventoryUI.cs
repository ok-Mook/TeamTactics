using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public RectTransform gridParent; // BackpackGrid object
    public InventorySlotUI slotPrefab;

    private ItemData heldItem;
    private int heldAmount;
    private Unit currentUnit;
    private Inventory currentInventory;

    private InventorySlotUI[] slotUIs;

    private void OnEnable() {
        if (currentInventory != null)
            currentInventory.OnChanged += Refresh;
    }

    private void OnDisable()
    {
        if (currentInventory != null)
            currentInventory.OnChanged -= Refresh;
    }

    private void Start()
    {
        BuildGrid();
        Refresh();
    }

    private void BuildGrid()
    {
        if (currentInventory == null || gridParent == null || slotPrefab == null) return;

        // clear existing children
        for (int i = gridParent.childCount - 1; i >= 0; i--)
            Destroy(gridParent.GetChild(i).gameObject);

        int total = currentInventory.columns * currentInventory.rows;
        slotUIs = new InventorySlotUI[total];

        for (int i = 0; i < total; i++)
        {
            var ui = Instantiate(slotPrefab, gridParent);
            ui.index = i;
            ui.owner = this;
            slotUIs[i] = ui;
        }
    }

    public void Refresh()
    {
        if (currentInventory == null || slotUIs == null) return;

        for (int i = 0; i < slotUIs.Length; i++)
        {
            slotUIs[i].Render(currentInventory.GetSlot(i));
        }
    }

    public void SetUnit(Unit unit)
    {
        if (currentInventory != null)
            currentInventory.OnChanged -= Refresh;

        currentUnit = unit;
        currentInventory = unit != null ? unit.Inventory : null;

        if (currentInventory != null)
            currentInventory.OnChanged += Refresh;
        
        BuildGrid();
        Refresh();
    }

    public void OnSlotLeftClick(int index)
    {
        if (currentInventory == null) return;

        InventorySlot slot = currentInventory.GetSlot(index);
        if (slot == null) return;

        // pick up
        if (heldItem == null)
        {
            if (slot.IsEmpty) return;

            heldItem = slot.item;
            heldAmount = slot.amount;
            currentInventory.SetSlot(index, null, 0);
            return;
        }

        // place
        if (slot.IsEmpty)
        {
            currentInventory.SetSlot(index, heldItem, heldAmount);
            heldItem = null;
            heldAmount = 0;
            return;
        }

        // stack
        if (slot.item == heldItem && heldItem.maxStack > 1)
        {
            int space = heldItem.maxStack - slot.amount;
            int move = Mathf.Min(space, heldAmount);
            slot.amount += move;
            heldAmount -= move;

            if (heldAmount <= 0)
            {
                heldItem = null;
                heldAmount = 0;
            }

            Refresh();
            return;
        }

        // swap
        ItemData tempItem = slot.item;
        int tempAmount = slot.amount;

        currentInventory.SetSlot(index, heldItem, heldAmount);

        heldItem = tempItem;
        heldAmount = tempAmount;
    }

    public void OnSlotRightClick(int index)
    {
        Debug.Log($"OnSlotRightClick reached. index = {index}");

        if (currentInventory == null)
        {
            Debug.LogError("currentInventory is NULL");
            return;
        }

        if (currentUnit == null)
        {
            Debug.LogError("currentUnit is NULL");
            return;
        }

        InventorySlot slot = currentInventory.GetSlot(index);

        if (slot == null)
        {
            Debug.LogError("slot is NULL");
            return;
        }

        if (slot.IsEmpty)
        {
            Debug.LogWarning("slot is empty");
            return;
        }

        Debug.Log($"Slot item = {slot.item.displayName}, type = {slot.item.type}");

        if (slot.item.type == ItemType.Consumable)
        {
            Debug.Log("Calling UseItem now");
            currentInventory.UseItem(index, currentUnit, currentUnit);
        }
    }

    public void SetInventory(Inventory inv)
    {
        if (currentInventory != null)
        {
            currentInventory.OnChanged -= Refresh;
        }

        currentInventory = inv;

        if (currentInventory != null)
        {
            currentInventory.OnChanged += Refresh;
        }

        BuildGrid();
        Refresh();
    }
}
