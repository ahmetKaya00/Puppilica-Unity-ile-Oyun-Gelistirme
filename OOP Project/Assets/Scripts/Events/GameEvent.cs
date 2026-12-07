using System;
using UnityEngine;

public static class GameEvent
{
    public static event Action<float, float> OnPlayerHealthChanged;
    public static event Action<string, int> OnEnemyKilled;
    public static event Action<WeaponDataSO> OnWeaponEquipped;

    public static void RaisePlayerHealthChanged(float currentHealth, float maxHealth)
    {
        OnPlayerHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    public static void RaiseEnemyKilled(string enemyName, int scoreReward)
    {
        OnEnemyKilled?.Invoke(enemyName, scoreReward);
    }

    public static void RaiseWeaponEquipped(WeaponDataSO weapon)
    {
        OnWeaponEquipped?.Invoke(weapon);
    }
}
