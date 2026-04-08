using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public RectTransform gridParent; // BackpackGrid object
    public InventorySlotUI slotPrefab;

    private ItemData heldItem;
    private int heldAmount;
    private Unit currentUnit;

    private InventorySlotUI[] slotUIs;

    private void OnEnable() {
        if (inventory != null)
            inventory.OnChanged += Refresh;
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.OnChanged -= Refresh;
    }

    private void Start()
    {
        BuildGrid();
        Refresh();
    }

    private void BuildGrid()
    {
        // clear existing children
        for (int i = gridParent.childCount - 1; i >= 0; i--)
            Destroy(gridParent.GetChild(i).gameObject);

        int total = inventory.columns * inventory.rows;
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
        var slot = inventory.GetSlot(index);

        // pick up
        if (heldItem == null)
        {
            if (slot.IsEmpty) return;
            heldItem = slot.item;
            heldAmount = slot.amount;
            inventory.SetSlot(index, null, 0);
            return;
        }

        // place
        if (slot.IsEmpty)
        {
            inventory.SetSlot(index, heldItem, heldAmount);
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

            // swap
            ItemData tempItem = slot.item;
            int tempAmount = slot.amount;

            inventory.SetSlot(index, heldItem, heldAmount);

            heldItem = tempItem;
            heldAmount = tempAmount;
        }
    }

    private Inventory currentInventory;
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

        public void OnSlotRightClick(int index)
    {
        if (currentInventory == null || currentUnit == null) return;

        InventorySlot slot = currentInventory.GetSlot(index);
        if (slot == null || slot.IsEmpty) return;

        if (slot.item.type == ItemType.Consumable)
        {
            currentInventory.UseItem(index, currentUnit, currentUnit);
        }
    }
}
