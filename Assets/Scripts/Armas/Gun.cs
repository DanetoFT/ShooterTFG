using System;
using UnityEngine;

/// <summary>
/// Clase base de todas las armas. Cada arma concreta hereda de aquí
/// (o de HitscanGun) y solo tiene que implementar Fire().
/// </summary>
public abstract class Gun : MonoBehaviour
{
    [Header("Identidad")]
    [SerializeField] private string weaponName = "Gun";
    [SerializeField] private Color weaponColor = Color.white;

    [Header("Munición y cadencia")]
    [SerializeField] protected int maxAmmo = 10;
    [Tooltip("Segundos entre disparos (más bajo = más cadencia)")]
    [SerializeField] protected float fireRate = 0.25f;
    [Tooltip("Si está activo, dispara mientras se mantiene pulsado")]
    [SerializeField] protected bool automatic = false;

    [Header("Referencias")]
    [Tooltip("Desde dónde se apunta (la cámara). Si está vacío, usa Camera.main")]
    [SerializeField] protected Transform aimOrigin;
    [Tooltip("Raíz del jugador. Si está vacío, usa la raíz de la jerarquía")]
    [SerializeField] protected Transform owner;

    public string WeaponName => weaponName;
    public Color WeaponColor => weaponColor;
    public int MaxAmmo => maxAmmo;
    public int CurrentAmmo { get; private set; }
    public bool IsAutomatic => automatic;

    /// <summary>Se lanza cuando el arma se queda sin munición.</summary>
    public event Action<Gun> OnAmmoDepleted;

    /// <summary>(munición actual, munición máxima). Útil para la UI.</summary>
    public event Action<int, int> OnAmmoChanged;

    private float nextFireTime;

    protected virtual void Awake()
    {
        if (aimOrigin == null && Camera.main != null) aimOrigin = Camera.main.transform;
        if (owner == null) owner = transform.root;
    }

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
        if (CurrentAmmo <= 0 || Time.time < nextFireTime || !CanFire()) return false;

        nextFireTime = Time.time + fireRate;
        CurrentAmmo--;
        Fire();
        OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo);

        if (CurrentAmmo <= 0 && NotifyDepletionOnLastShot)
            NotifyAmmoDepleted();

        return true;
    }

    /// <summary>Condición extra para poder disparar (p. ej. el boomerang tiene que estar en la mano).</summary>
    protected virtual bool CanFire() => true;

    /// <summary>
    /// Si es false, el arma avisa ella misma de que se ha quedado sin munición
    /// (útil cuando el último ataque tarda en resolverse: martillo, boomerang).
    /// </summary>
    protected virtual bool NotifyDepletionOnLastShot => true;

    protected void NotifyAmmoDepleted() => OnAmmoDepleted?.Invoke(this);

    /// <summary>Lo que hace cada arma al disparar.</summary>
    protected abstract void Fire();
}
