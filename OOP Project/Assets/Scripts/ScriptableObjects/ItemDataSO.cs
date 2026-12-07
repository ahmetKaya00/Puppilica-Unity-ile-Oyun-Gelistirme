using UnityEngine;

public enum ItemType
{
    Consumable,
    Weapon,
    Material,
    QuestItem,
}

[CreateAssetMenu(fileName = "NewItem", menuName = "RPG System/Inventory/Generic Item")]
public class ItemDataSO : ScriptableObject
{
    public string itemName = "Yeni Eşya";
    public ItemType itemType = ItemType.Material;
    public Sprite icon;
    [TextArea(2, 3)]
    public string description = "Eşya açıklaması";

    public bool isStackable = true;
    public int maxStackSize = 99;
    public int goldValue = 10;

    public virtual void UseItem()
    {
        Debug.Log($"[Eşya Kullanımı] {itemName} kullanıldı!</color>");
    }
}
