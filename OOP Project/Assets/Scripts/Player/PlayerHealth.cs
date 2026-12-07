using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        GameEvent.RaisePlayerHealthChanged(currentHealth, maxHealth);
    }


    public void TakeDamage(float damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - damage, 0f, maxHealth);
        Debug.Log($"<color=red>[OYUNCU]</color>{damage} hasar aldı! Kalan can: {currentHealth}");


        GameEvent.RaisePlayerHealthChanged(currentHealth, maxHealth);

        if(currentHealth <= 0)
        {
           Debug.Log("<color=red>[OYUNCU]</color> Oyuncu öldü!");
        }
    }

    public void Heal(float healAmount)
    {
        currentHealth = Mathf.Clamp(currentHealth + healAmount, 0f, maxHealth);
        Debug.Log($"<color=green>[OYUNCU]</color> {healAmount} can yenilendi! Kalan can: {currentHealth}");
        GameEvent.RaisePlayerHealthChanged(currentHealth, maxHealth);
    }
}
