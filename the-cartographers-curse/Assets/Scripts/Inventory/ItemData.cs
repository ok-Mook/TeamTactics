using UnityEngine;

// Item types
public enum ItemType {
    Consumable,
    KeyItem,
    Equipment,
    Material
}

[CreateAssetMenu(menuName = "Item/ItemData")]
// ScriptableObject to hold item data
public class ItemData : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;
    public ItemType type;

    [Min(1)] public int maxStack = 1;

    [TextArea(2, 5)]
    public string description;

    [Header("Consumable")]
    public UnitAbility useAbility;
}
