using UnityEngine;

[CreateAssetMenu(fileName = "NewPotion", menuName = "RPG System/Inventory/Health Potion")]
public class PotionDataSO : ItemDataSO
{
    public float healAmount = 40f;

    public override void UseItem()
    {
        Debug.Log($"[İksir Kullanıldı] {itemName} kullanıldı ve {healAmount} can yenilendi!");
    }
}
