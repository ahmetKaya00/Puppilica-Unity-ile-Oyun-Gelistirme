using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private WeaponDataSO equippedWeapon;
    [SerializeField] private List<ItemDataSO> inventory = new List<ItemDataSO>();

    private void Start()
    {
        if(equippedWeapon != null) {
            GameEvent.RaiseWeaponEquipped(equippedWeapon);
        }
    }
    private void Update()
    {
        if (Keyboard.current == null) return;

        if(Keyboard.current.hKey.wasPressedThisFrame)
        {
            UseFirstItemInvertory();
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("--OYUNCU ALAN SALDIRISI YAPTI--");
            PerformWeaponAttack();
        }
        if(Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (playerHealth != null) playerHealth.TakeDamage(20f);
        }
    }

    private void PerformWeaponAttack()
    {
        if(equippedWeapon == null)
        {
            Debug.LogWarning("Oyuncunun silahı yok!");
            return;
        }

        float damage = equippedWeapon.CalculateFinalDamage();
        Debug.Log($"--{equippedWeapon.itemName} İLE SALDIRILDI! Hasar: {damage}--");

        MonoBehaviour[] damageableObjects = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        foreach (var obj in damageableObjects)
        {
            if (obj is IDamageable damageable)
            {
                damageable.TakeDamage(damage);
            }
        }
    }

    private void UseFirstItemInvertory()
    {
        if(inventory.Count >0 && inventory[0] is PotionDataSO potion)
        {
            inventory[0].UseItem();
            if(playerHealth != null)
            {
                playerHealth.Heal(potion.healAmount);
            }
        }
        else
        {
            Debug.Log("Çantada kullanılacak bir eşya yok!");
        }
    }
}

