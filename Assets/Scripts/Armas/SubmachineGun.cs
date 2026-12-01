using UnityEngine;

/// <summary>
/// Ametralladora / subfusil: automática, con dispersión y retroceso.
/// Cadencia = "Fire Rate" (segundos entre balas), retroceso = "Recoil Vertical/Horizontal".
/// </summary>
public class SubmachineGun : HitscanGun
{
    [Header("Subfusil")]
    [Tooltip("Dispersión máxima de cada bala en grados")]
    [SerializeField, Range(0f, 15f)] private float spreadAngle = 3f;

    private void Reset()
    {
        automatic = true;
        fireRate = 0.08f;
        maxAmmo = 40;
        damage = 8f;
        recoilVertical = 0.6f;
        recoilHorizontal = 0.4f;
    }

    protected override void Fire()
    {
        PlayMuzzleFlash();
        ShootRay(GetSpreadDirection(spreadAngle), damage, out _);
        ApplyRecoil();
    }
}
