using UnityEngine;

public class ExplosiveBarrel : MonoBehaviour, IDamageable
{
    [SerializeField] private float barrelHealth = 30f;

    public void TakeDamage(float damageAmount)
    {
        barrelHealth -= damageAmount;
        Debug.Log($"<color=yellow>[Hasar] Patlayıcı Varil ({gameObject.name}) {damageAmount} hasar aldı! Kalan can: {barrelHealth}</color>");
        if (barrelHealth <= 0)
        {
            Explode();
        }
    }

    private void Explode()
    {
        Debug.Log($"<color=red>[Patlama] Patlayıcı Varil ({gameObject.name}) patladı!</color>");
        // Burada patlama efektlerini ve hasar mekaniklerini ekleyebilirsiniz.
        Destroy(gameObject);
    }
}
