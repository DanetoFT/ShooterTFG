using UnityEngine;

/// <summary>
/// Escopeta: varios raycasts en cono y empuja al jugador hacia atrás
/// (más fuerte si está en el aire). Necesita PlayerKnockback en el jugador.
/// </summary>
public class Shotgun : HitscanGun
{
    [Header("Escopeta")]
    [Tooltip("Número de perdigones por disparo")]
    [SerializeField, Range(1, 30)] private int pellets = 8;
    [Tooltip("Apertura del cono en grados")]
    [SerializeField, Range(0f, 30f)] private float spreadAngle = 8f;
    // Nota: "Damage" es el daño de CADA perdigón

    [Header("Empuje al jugador")]
    [Tooltip("Velocidad (m/s) con la que se empuja al jugador hacia atrás")]
    [SerializeField] private float knockbackForce = 6f;
    [Tooltip("Multiplicador del empuje si el jugador está en el aire")]
    [SerializeField] private float airMultiplier = 2f;

    private PlayerKnockback knockback;

    private void Reset()
    {
        automatic = false;
        fireRate = 0.9f;
        maxAmmo = 6;
        damage = 8f;
        range = 40f;
        recoilVertical = 5f;
        recoilHorizontal = 1f;
    }

    protected override void Fire()
    {
        PlayMuzzleFlash();

        for (int i = 0; i < pellets; i++)
            ShootRay(GetSpreadDirection(spreadAngle), damage, out _);

        ApplyRecoil();
        PushPlayer();
    }

    private void PushPlayer()
    {
        if (knockback == null && owner != null)
            knockback = owner.GetComponentInChildren<PlayerKnockback>();
        if (knockback == null) return;

        float force = knockbackForce * (knockback.IsGrounded ? 1f : airMultiplier);
        knockback.Apply(-aimOrigin.forward * force); // si disparas al suelo, te impulsa hacia arriba
    }
}
