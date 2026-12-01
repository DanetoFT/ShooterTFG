using UnityEngine;
using UnityEngine.InputSystem; // Input System nuevo (por defecto en Unity 6)

/// <summary>
/// Dispara el arma que haya dado la ruleta.
/// Armas automáticas: mientras se mantiene el clic. Semiautomáticas: un disparo por clic.
/// </summary>
public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private WeaponRoulette roulette;

    private void Update()
    {
        Gun gun = roulette.CurrentGun;
        if (gun == null || Mouse.current == null) return;

        bool wantsToShoot = gun.IsAutomatic
            ? Mouse.current.leftButton.isPressed
            : Mouse.current.leftButton.wasPressedThisFrame;

        if (wantsToShoot) gun.TryShoot();

        // Con el Input Manager antiguo:
        // bool wantsToShoot = gun.IsAutomatic ? Input.GetButton("Fire1") : Input.GetButtonDown("Fire1");
    }
}
