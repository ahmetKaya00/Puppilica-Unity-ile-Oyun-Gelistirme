using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "RPG System/Enemy Data")]
public class EnemyDataSO : ScriptableObject
{
    public string enemyName = "Yeni Düşman";
    [TextArea(2,4)]
    public string description = "Düşman açıklaması...";
    public Sprite enemyIcon;

    public float maxHealth = 100f;
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4.5f;
    public float baseDamage = 15f;

    public float armor = 0f;
    public float maxMana = 0f;

    public float viewRadius = 14f;
    [Range(0f, 360f)]
    public float viewAngle = 90f;
    public float waypointWaitTime = 2f;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
}
