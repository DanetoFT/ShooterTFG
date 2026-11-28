using UnityEngine;

/// <summary>Ejemplo de arma concreta: dispara un proyectil con Rigidbody.</summary>
public class Pistol : Gun
{
    [SerializeField] private Transform muzzle;
    [SerializeField] private Rigidbody bulletPrefab;
    [SerializeField] private float bulletSpeed = 30f;
    [SerializeField] private float bulletLifetime = 3f;

    protected override void Fire()
    {
        Rigidbody bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        bullet.linearVelocity = muzzle.forward * bulletSpeed;
        Destroy(bullet.gameObject, bulletLifetime);
    }
}