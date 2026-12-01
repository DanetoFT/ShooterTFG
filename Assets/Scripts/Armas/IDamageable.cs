using UnityEngine;

/// <summary>Cualquier cosa que pueda recibir daño (enemigos, barriles, objetivos...).</summary>
public interface IDamageable
{
    void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitDirection);
}
