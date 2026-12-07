using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "RPG System/Enemy Data")]
public class EnemyDataSO : ScriptableObject
{
    public string enemyName = "Yeni Düşman";
    [TextArea(2,4)]
    public string description = "Düşman açıklaması...";
    public Sprite enemyIcon;

    public float maxHealth = 100f;
    public float moveSpeed = 3.5f;
    public float baseDamage = 15f;

    public float armor = 0f;
    public float maxMana = 0f;
}
