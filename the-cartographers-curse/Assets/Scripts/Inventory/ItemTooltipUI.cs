using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemTooltipUI : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text typeText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Vector2 offset = new Vector2(15f, -15f);

    private bool isShowing;

    private void Start()
    {
        Hide();
    }

    private void Update()
    {
        if (isShowing && Mouse.current != null)
        {
            transform.position = Mouse.current.position.ReadValue() + offset;     
        }
    }

    public void Show(ItemData item)
    {
        if (item == null) return;

        root.SetActive(true);
        isShowing = true;

        nameText.text = item.displayName;
        typeText.text = item.type.ToString();
        descriptionText.text = GetDescription(item);
    }

    public void Hide()
    {
        root.SetActive(false);
        isShowing = false;
    }

    private string GetDescription(ItemData item)
    {
        string text = item.description;

        if (item.type == ItemType.Consumable && item.useAbility != null)
        {
            if (!string.IsNullOrEmpty(text))
                text += "\n\n";

            text += $"Uses ability: {item.useAbility.abilityName}";
        }

        return text;
    }
}
