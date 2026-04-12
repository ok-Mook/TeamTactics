using UnityEngine;
using TMPro;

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

    [Header("Unit UI")]
    [SerializeField] private TMP_Text characterNameText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text manaText;
    [SerializeField] private TMP_Text statsText;

    [Header("Equipment / Spells")]
    [SerializeField] private TMP_Text equippedWeaponText;
    [SerializeField] private TMP_Text equippedSpellsText;
    [SerializeField] private ItemTooltipUI tooltipUI;
 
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

    private void Update()
    {
        // updates HP/mana labels live
        if (currentUnit != null)
        {
            RefreshUnitInfo();
        }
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
            ui.SetTooltip(tooltipUI);
            slotUIs[i] = ui;
        }
    }

    public void Refresh()
    {
        RefreshUnitInfo();

        if (currentInventory == null || slotUIs == null) return;

        for (int i = 0; i < slotUIs.Length; i++)
        {
            slotUIs[i].Render(currentInventory.GetSlot(i));
        }
    }

    private void RefreshUnitInfo()
    {
        if (currentUnit == null)
        {
            if (characterNameText != null) characterNameText.text = "";
            if (healthText != null) healthText.text = "";
            if (manaText != null) manaText.text = "";
            if (statsText != null) statsText.text = "";
            if (equippedWeaponText != null) equippedWeaponText.text = "";
            if (equippedSpellsText != null) equippedSpellsText.text = "";
            return;
        }

        if (characterNameText != null)
            characterNameText.text = currentUnit.name;

        if (healthText != null)
            healthText.text = $"Health: {currentUnit.currentHP}/{currentUnit.maxHP}";
    
        if (manaText != null)
            manaText.text = $"Mana: {currentUnit.currentMana}/{currentUnit.maxMana}";

        if (statsText != null)
        {
            statsText.text = 
                $"Stats:\n" +
                $"{currentUnit.STR} Strength\n" +
                $"{currentUnit.END} Defense\n" +
                $"{currentUnit.INT} Intelligence\n" +
                $"{currentUnit.AGI} Agility\n" +
                $"{currentUnit.DEX} Dexterity";
        }

        if (equippedSpellsText != null)
        {
            if (currentUnit.Abilities != null && currentUnit.Abilities.Count > 0)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.AppendLine("Equipped Spells:");

                foreach (var ability in currentUnit.Abilities)
                {
                    if (ability == null) continue;
                    sb.AppendLine($"{ability.abilityName}: {ability.manaCost} MP");
                }

                equippedSpellsText.text = sb.ToString();
            }
            else
            {
                equippedSpellsText.text = "Equipped Spells:\nNone";
            }
        }

        if (equippedWeaponText != null)
        {
            equippedWeaponText.text = "Equipped Weapon:\nNone";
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
        RefreshUnitInfo();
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
            RefreshUnitInfo();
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
