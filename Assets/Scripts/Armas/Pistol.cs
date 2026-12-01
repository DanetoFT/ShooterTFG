using UnityEngine;

/// <summary>Pistola semiautomática: un raycast por clic.</summary>
public class Pistol : HitscanGun
{
    [Header("Pistola")]
    [SerializeField, Range(0f, 10f)] private float spreadAngle = 0.5f;

    private void Reset()
    {
        automatic = false;
        fireRate = 0.25f;
        maxAmmo = 12;
        damage = 20f;
        recoilVertical = 1.5f;
        recoilHorizontal = 0.3f;
    }

    protected override void Fire()
    {
        PlayMuzzleFlash();
        ShootRay(GetSpreadDirection(spreadAngle), damage, out _);
        ApplyRecoil();
    }
}
