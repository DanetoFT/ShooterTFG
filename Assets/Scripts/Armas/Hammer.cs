using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Martillo: golpe al suelo con daño en área delante del jugador.
/// Cada golpe gasta 1 de munición. El radio se ve como gizmo naranja al seleccionarlo.
/// </summary>
public class Hammer : Gun
{
    [Header("Golpe en área")]
    [SerializeField] private float damage = 40f;
    [Tooltip("Radio del golpe (tamaño del área)")]
    [SerializeField] private float radius = 3f;
    [Tooltip("Distancia por delante del jugador donde cae el golpe")]
    [SerializeField] private float forwardOffset = 1.5f;
    [Tooltip("Tiempo entre pulsar y el impacto (para cuadrarlo con la animación)")]
    [SerializeField] private float windup = 0.25f;
    [Tooltip("Multiplicador de daño en el borde del área (1 = mismo daño en todo el área)")]
    [SerializeField, Range(0f, 1f)] private float edgeDamageMultiplier = 0.4f;
    [Tooltip("Capas que reciben el golpe. Quita la capa del jugador")]
    [SerializeField] private LayerMask hitMask = ~0;

    [Header("Empuje a objetos físicos")]
    [SerializeField] private float explosionForce = 10f;
    [SerializeField] private float upwardsModifier = 1f;

    [Header("Suelo")]
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float groundCheckHeight = 2f;

    [Header("Efectos")]
    [SerializeField] private Animator weaponAnimator;
    [SerializeField] private string attackTrigger = "Attack";
    [SerializeField] private ParticleSystem slamEffectPrefab;
    [SerializeField] private float effectLifetime = 2f;
    [Tooltip("Escala el efecto con el radio (diseña el prefab para radio 1 y usa Scaling Mode = Hierarchy)")]
    [SerializeField] private bool scaleEffectWithRadius = true;

    private readonly Collider[] buffer = new Collider[64];
    private readonly HashSet<IDamageable> damaged = new HashSet<IDamageable>();
    private readonly HashSet<Rigidbody> pushed = new HashSet<Rigidbody>();

    // El último golpe tarda "windup" en caer: avisamos de la munición agotada después
    protected override bool NotifyDepletionOnLastShot => false;

    private void Reset()
    {
        automatic = false;
        fireRate = 1f;
        maxAmmo = 5;
    }

    protected override void Fire()
    {
        if (weaponAnimator != null) weaponAnimator.SetTrigger(attackTrigger);
        StartCoroutine(SlamRoutine());
    }

    private IEnumerator SlamRoutine()
    {
        if (windup > 0f) yield return new WaitForSeconds(windup);

        Vector3 center = GetImpactPoint();
        DealAreaDamage(center);
        SpawnEffect(center);

        if (CurrentAmmo <= 0) NotifyAmmoDepleted();
    }

    private Vector3 GetImpactPoint()
    {
        Transform basis = owner != null ? owner : transform;
        Vector3 forward = aimOrigin != null ? aimOrigin.forward : basis.forward;
        forward = Vector3.ProjectOnPlane(forward, Vector3.up);
        if (forward.sqrMagnitude < 0.001f) forward = basis.forward;
        forward.Normalize();

        Vector3 point = basis.position + forward * forwardOffset;

        // Busca el suelo debajo de ese punto
        if (Physics.Raycast(point + Vector3.up * groundCheckHeight, Vector3.down, out RaycastHit hit,
                            groundCheckHeight * 2f, groundMask, QueryTriggerInteraction.Ignore))
            point = hit.point;

        return point;
    }

    private void DealAreaDamage(Vector3 center)
    {
        damaged.Clear();
        pushed.Clear();

        int count = Physics.OverlapSphereNonAlloc(center, radius, buffer, hitMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            Collider col = buffer[i];
            if (owner != null && col.transform.IsChildOf(owner)) continue;

            Vector3 closest = col.bounds.ClosestPoint(center);
            float t = Mathf.Clamp01(Vector3.Distance(center, closest) / radius);
            float multiplier = Mathf.Lerp(1f, edgeDamageMultiplier, t);

            IDamageable target = col.GetComponentInParent<IDamageable>();
            if (target != null && damaged.Add(target))
                target.TakeDamage(damage * multiplier, closest, (closest - center).normalized);

            Rigidbody rb = col.attachedRigidbody;
            if (rb != null && !rb.isKinematic && pushed.Add(rb))
                rb.AddExplosionForce(explosionForce, center, radius, upwardsModifier, ForceMode.Impulse);
        }
    }

    private void SpawnEffect(Vector3 center)
    {
        if (slamEffectPrefab == null) return;
        ParticleSystem fx = Instantiate(slamEffectPrefab, center, Quaternion.identity);
        if (scaleEffectWithRadius) fx.transform.localScale = Vector3.one * radius;
        Destroy(fx.gameObject, effectLifetime);
    }

    private void OnDrawGizmosSelected()
    {
        Transform basis = owner != null ? owner : transform.root;
        Vector3 forward = Vector3.ProjectOnPlane(basis.forward, Vector3.up).normalized;
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.8f);
        Gizmos.DrawWireSphere(basis.position + forward * forwardOffset, radius);
    }
}
