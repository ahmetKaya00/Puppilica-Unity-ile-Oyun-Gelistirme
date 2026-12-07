using UnityEngine;

public class OrcEnemy : BaseEnemy
{
    [SerializeField] private float armor = 10f;
    [SerializeField] private float axeDamage = 35f;

    public override void Attack()
    {
        Debug.Log($"<color=green>[Saldırı] {enemyData.enemyName} ({gameObject.name}) {axeDamage} hasar verdi!</color>");
    }
    public override void TakeDamage(float damageAmount)
    {
       float finalDamage = Mathf.Max(damageAmount - armor, 1f);

        Debug.Log($"<color=orange>[Zırh]</color> {enemyData.enemyName} zırhı sayesinde {damageAmount - finalDamage} hasar engelledi!");

        base.TakeDamage(finalDamage);
    }


}
