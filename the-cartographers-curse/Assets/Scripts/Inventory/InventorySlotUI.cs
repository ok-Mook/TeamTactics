using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Set by InventoryUI at runtime")]
    public int index;
    public InventoryUI owner;

    [Header("Assign in Inspector (Slot prefab)")]
    public Image icon;
    public TMP_Text amountText;

    private ItemTooltipUI tooltipUI;
    private ItemData currentItem;

    public void SetTooltip(ItemTooltipUI tooltip)
    {
        tooltipUI = tooltip;
    }

    public void Render(InventorySlot slot)
    {
        if (slot == null || slot.IsEmpty)
        {
            currentItem = null;
            icon.enabled = false;
            icon.sprite = null;
            amountText.text = "";
            return;
        }

        currentItem = slot.item;
        icon.enabled = true;
        icon.sprite = slot.item.icon;

        amountText.text = (slot.item.maxStack > 1 && slot.amount > 1)
            ? slot.amount.ToString()
            : "";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (owner == null) return;

        if (eventData.button == PointerEventData.InputButton.Left)
            owner.OnSlotLeftClick(index);
        else if (eventData.button == PointerEventData.InputButton.Right)
            owner.OnSlotRightClick(index);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentItem != null && tooltipUI != null)
        {
            tooltipUI.Show(currentItem);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltipUI != null)
        {
            tooltipUI.Hide();
        }
    }
}
