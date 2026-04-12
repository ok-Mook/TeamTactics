using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour, IPointerClickHandler
{
    [Header("Set by InventoryUI at runtime")]
    public int index;
    public InventoryUI owner;

    [Header("Assign in Inspector (Slot prefab)")]
    public Image iconImage;
    public TMP_Text amountText;

    public void Render(InventorySlot slot)
    {
        if (slot == null || slot.IsEmpty)
        {
            iconImage.enabled = false;
            amountText.text = "";
            return;
        }

        iconImage.enabled = true;
        iconImage.sprite = slot.item.icon;

        // only show count if stackable and more than 1
        amountText.text = (slot.item.maxStack > 1 && slot.amount > 1)
            ? slot.amount.ToString()
            : "";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"Slot clicked. Button = {eventData.button}, index = {index}, owner null? {owner == null}");
        
        if (owner == null) return;
        
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Debug.Log("Calling OnSlotLeftClick");
            owner.OnSlotLeftClick(index);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log("Calling OnSlotRightClick");
            owner.OnSlotRightClick(index);
        }
    }
}
