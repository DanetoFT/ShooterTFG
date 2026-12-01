using System.Collections;
using UnityEngine;

/// <summary>
/// Base para armas de disparo por raycast: daño, alcance, spread,
/// muzzle flash, efecto de impacto y retroceso de cámara.
/// </summary>
public abstract class HitscanGun : Gun
{
    [Header("Raycast")]
    [SerializeField] protected float damage = 10f;
    [SerializeField] protected float range = 100f;
    [Tooltip("Capas a las que puede impactar. Quita la capa del jugador")]
    [SerializeField] protected LayerMask hitMask = ~0;
    [Tooltip("Fuerza aplicada a los Rigidbody impactados")]
    [SerializeField] protected float impactForce = 5f;

    [Header("Efectos")]
    [SerializeField] protected ParticleSystem muzzleFlash;
    [SerializeField] protected ParticleSystem impactEffectPrefab;
    [SerializeField] protected float impactEffectLifetime = 2f;
    [Tooltip("Velocidad (m/s) a la que 'viaja' la bala para el efecto de impacto: el efecto aparece tras distancia / velocidad. 0 = aparece al instante. El daño siempre es instantáneo")]
    [SerializeField] protected float bulletVisualSpeed = 300f;

    [Header("Retroceso de cámara")]
    [Tooltip("Grados que sube la cámara por disparo")]
    [SerializeField] protected float recoilVertical = 1f;
    [Tooltip("Grados aleatorios hacia los lados por disparo")]
    [SerializeField] protected float recoilHorizontal = 0.2f;

    private CameraRecoil cameraRecoil;

    private bool muzzleWarned;

    protected void PlayMuzzleFlash()
    {
        if (muzzleFlash == null)
        {
            if (!muzzleWarned) { Debug.LogWarning($"{name}: no hay Muzzle Flash asignado.", this); muzzleWarned = true; }
            return;
        }

        // Si has arrastrado un prefab del Project en vez de un objeto de la escena, no se verá nunca
        if (!muzzleFlash.gameObject.scene.IsValid())
        {
            if (!muzzleWarned) { Debug.LogWarning($"{name}: el Muzzle Flash es un asset del Project, no un objeto de la escena/prefab del arma.", this); muzzleWarned = true; }
            return;
        }

        // Si el Stop Action del sistema es "Disable", se apaga solo al acabar y Play() no funciona en un objeto inactivo
        if (!muzzleFlash.gameObject.activeSelf) muzzleFlash.gameObject.SetActive(true);

        // Reinicia el efecto en cada disparo (si no, con cadencia alta no se vería)
        muzzleFlash.Clear(true);
        muzzleFlash.Play(true);
    }

    /// <summary>Dirección de apuntado con una desviación aleatoria dentro de un cono.</summary>
    protected Vector3 GetSpreadDirection(float spreadAngle)
    {
        Vector3 forward = aimOrigin.forward;
        if (spreadAngle <= 0f) return forward;

        Vector2 offset = Random.insideUnitCircle * Mathf.Tan(spreadAngle * Mathf.Deg2Rad);
        return (forward + aimOrigin.right * offset.x + aimOrigin.up * offset.y).normalized;
    }

    /// <summary>Lanza un raycast desde la cámara, aplica daño y genera el impacto.</summary>
    protected bool ShootRay(Vector3 direction, float rayDamage, out RaycastHit hit)
    {
        if (Physics.Raycast(aimOrigin.position, direction, out hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            ApplyHit(hit.collider, hit.point, hit.normal, direction, rayDamage);
            return true;
        }
        return false;
    }

    protected void ApplyHit(Collider col, Vector3 point, Vector3 normal, Vector3 direction, float amount)
    {
        IDamageable target = col.GetComponentInParent<IDamageable>();
        if (target != null) target.TakeDamage(amount, point, direction);

        Rigidbody rb = col.attachedRigidbody;
        if (rb != null && !rb.isKinematic)
            rb.AddForceAtPosition(direction * impactForce, point, ForceMode.Impulse);

        SpawnImpact(point, normal);
    }

    protected void SpawnImpact(Vector3 point, Vector3 normal)
    {
        if (impactEffectPrefab == null) return;

        float delay = 0f;
        if (bulletVisualSpeed > 0f && aimOrigin != null)
            delay = Vector3.Distance(aimOrigin.position, point) / bulletVisualSpeed;

        if (delay <= 0.001f) CreateImpact(point, normal);
        else StartCoroutine(SpawnImpactDelayed(point, normal, delay));
    }

    private IEnumerator SpawnImpactDelayed(Vector3 point, Vector3 normal, float delay)
    {
        yield return new WaitForSeconds(delay);
        CreateImpact(point, normal);
    }

    private void CreateImpact(Vector3 point, Vector3 normal)
    {
        ParticleSystem fx = Instantiate(impactEffectPrefab, point + normal * 0.01f, Quaternion.LookRotation(normal));
        fx.Play(true); // por si el prefab tiene Play On Awake desactivado
        Destroy(fx.gameObject, impactEffectLifetime);
    }

    protected void ApplyRecoil()
    {
        if (cameraRecoil == null && aimOrigin != null)
            cameraRecoil = aimOrigin.GetComponentInParent<CameraRecoil>();

        if (cameraRecoil != null)
            cameraRecoil.AddRecoil(recoilVertical, recoilHorizontal);
    }
}