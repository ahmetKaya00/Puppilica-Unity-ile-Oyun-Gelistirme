using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "RPG System/Inventory/Weapon Data")]
public class WeaponDataSO : ItemDataSO
{
    public float damage = 30f;
    public float attackCooldown = 0.8f;

    [Range(0f, 100f)]
    public float criticalChance = 15f;
    public float criticalMultiplier = 2f;

    public float CalculateFinalDamage()
    {
        float roll = Random.Range(0f, 100f);
        if(roll <= criticalChance)
        {
            float finalDamage = damage * criticalMultiplier;
            Debug.Log($"[Kritik Vuruş] {itemName} kritik vuruş yaptı! Hasar: {finalDamage}");
            return finalDamage;
        }
        else
        {
            Debug.Log($"[Normal Vuruş] {itemName} normal vuruş yaptı. Hasar: {damage}");
            return damage;
        }
    }
    public override void UseItem()
    {
        Debug.Log($"[Silah Kuşanıldı] {itemName} eline aldı!{damage} hasar verdi!");
    }
}
