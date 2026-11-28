using System;
using UnityEngine;

/// <summary>
/// Clase base de todas las armas. Cada arma concreta hereda de aquí
/// y solo tiene que implementar Fire().
/// </summary>
public abstract class Gun : MonoBehaviour
{
    [Header("Identidad")]
    [SerializeField] private string weaponName = "Gun";
    [SerializeField] private Color weaponColor = Color.white;

    [Header("Munición y cadencia")]
    [SerializeField] private int maxAmmo = 10;
    [SerializeField] private float fireRate = 0.25f; // segundos entre disparos

    public string WeaponName => weaponName;
    public Color WeaponColor => weaponColor;
    public int MaxAmmo => maxAmmo;
    public int CurrentAmmo { get; private set; }

    /// <summary>Se lanza cuando el arma se queda sin munición.</summary>
    public event Action<Gun> OnAmmoDepleted;

    /// <summary>(munición actual, munición máxima). Útil para la UI.</summary>
    public event Action<int, int> OnAmmoChanged;

    private float nextFireTime;

    public virtual void Equip()
    {
        CurrentAmmo = maxAmmo;
        nextFireTime = 0f;
        gameObject.SetActive(true);
        OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo);
    }

    public virtual void Unequip()
    {
        gameObject.SetActive(false);
    }

    /// <summary>Intenta disparar. Devuelve true si ha disparado.</summary>
    public bool TryShoot()
    {
        if (CurrentAmmo <= 0 || Time.time < nextFireTime) return false;

        nextFireTime = Time.time + fireRate;
        CurrentAmmo--;
        Fire();
        OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo);

        if (CurrentAmmo <= 0)
            OnAmmoDepleted?.Invoke(this);

        return true;
    }

    /// <summary>Lo que hace cada arma al disparar (bala, raycast, escopeta...).</summary>
    protected abstract void Fire();
}