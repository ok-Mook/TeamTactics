using UnityEngine;

// Item types
public enum ItemType {
    Cosumable,
    KeyItem,
    Equipment,
    Material
}

[CreateAssetMenu(menuName = "Inventory/Item")]
// ScriptableObject to hold item data
public class ItemData : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;
    public ItemType type;

    [Min(1)] public int maxStack = 1;
}
