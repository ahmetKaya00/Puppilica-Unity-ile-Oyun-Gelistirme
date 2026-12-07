using UnityEngine;

public abstract class BaseEnemy : MonoBehaviour, IDamageable
{
    [SerializeField] protected EnemyDataSO enemyData;
    protected float currentHealth;



    protected virtual void Start()
    {
        if(enemyData == null)
        {
            Debug.Log($"{gameObject.name} objesine EnemyDataSO atanmış!");
            return;
        }

        currentHealth = enemyData.maxHealth;
        Debug.Log($"[SİSTEM] {enemyData.enemyName} sahneye çıktı! Can: {currentHealth} | Hız: {enemyData.moveSpeed}");
    }

    public virtual void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log($"<color=yellow>[Hasar] {enemyData.enemyName} ({gameObject.name}) {damageAmount} hasar aldı! Kalan can: {currentHealth}</color>");

        if(currentHealth <= 0 )
        {
            Die();
        }
    }

    public abstract void Attack();

    protected virtual void Die()
    {
        Debug.Log($"<color=red>[Ölüm] {enemyData.enemyName} ({gameObject.name}) öldü!</color>");
        Destroy(gameObject);
    }
}
