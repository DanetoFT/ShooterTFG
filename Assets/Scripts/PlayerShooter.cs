using UnityEngine;
using UnityEngine.InputSystem; // Input System nuevo (por defecto en Unity 6)

/// <summary>Dispara el arma que haya dado la ruleta mientras se mantiene el clic izquierdo.</summary>
public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private WeaponRoullette roulette;

    private void Update()
    {
        if (roulette.CurrentGun == null) return;

        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            roulette.CurrentGun.TryShoot();

        // Con el Input Manager antiguo sería: if (Input.GetButton("Fire1"))
    }
}