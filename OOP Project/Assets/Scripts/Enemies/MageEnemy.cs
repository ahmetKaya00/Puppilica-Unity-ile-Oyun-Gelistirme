using UnityEngine;

public class MageEnemy : BaseEnemy
{
    [SerializeField] private float currentMana = 50f;
    [SerializeField] private float fireballManaCost = 20f;

    public override void Attack()
    {
        if (currentMana >= fireballManaCost)
        {
            currentMana -= fireballManaCost;
            Debug.Log($"<color=cyan>[Büyücü Saldırısı]</color> {enemyData.enemyName} ({gameObject.name}) {fireballManaCost} mana harcayarak ateş topu saldırısı yaptı!");
        }
        else
        {
            Debug.Log($"<color=cyan>[BÜYÜCÜ]</color> {enemyData.enemyName} manası bittiği için asası ile vurdu");
        }
    }
}
