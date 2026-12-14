using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private Image healthBarFill;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI weaponText;

    private int currentScore = 0;

    private void OnEnable()
    {
        GameEvent.OnPlayerHealthChanged += UpdateHealthUI;
        GameEvent.OnEnemyKilled += UpdateScoreUI;
        GameEvent.OnWeaponEquipped += UpdateWeaponUI;
    }
    
    private void OnDisable()
    {
        GameEvent.OnPlayerHealthChanged -= UpdateHealthUI;
        GameEvent.OnEnemyKilled -= UpdateScoreUI;
        GameEvent.OnWeaponEquipped -= UpdateWeaponUI;
    }   

    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if(healthBarFill != null) {
            healthBarFill.fillAmount = currentHealth / maxHealth;
        }

        if (healthText != null)
        {
            healthText.text = $"Can: {currentHealth} / {maxHealth}";
        }
    }

    private void UpdateScoreUI(string enemyName, int rewardScore)
    {
        currentScore += rewardScore;
        scoreText.text = $"Skor: {currentScore}";
    }

    private void UpdateWeaponUI(WeaponDataSO weaponData)
    {
        if (weaponText != null && weaponData != null)
        {
            weaponText.text = $"Silah: {weaponData.itemName}";

        }
    }
}
