using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Proyectil del boomerang. Prefab: Rigidbody + Collider con "Is Trigger" activado,
/// y el modelo como hijo (asígnalo en "Model" para que gire sobre sí mismo).
/// Ida: avanza curvándose ligeramente. Vuelta: gira hacia la mano y la persigue.
/// Puede golpear al mismo enemigo una vez a la ida y otra a la vuelta.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BoomerangProjectile : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private Transform model;
    [SerializeField] private float spinSpeed = 1080f;
    [SerializeField] private Vector3 spinAxis = Vector3.up;

    [Header("Efectos")]
    [SerializeField] private ParticleSystem hitEffectPrefab;
    [SerializeField] private float hitEffectLifetime = 2f;

    private Rigidbody rb;
    private BoomerangGun gun;
    private Transform owner;
    private Transform catchTarget;
    private BoomerangSettings settings;

    private Vector3 direction;
    private float flightTime;
    private float returnTime;
    private float distanceTravelled;
    private bool returning;
    private readonly HashSet<IDamageable> hitThisPass = new HashSet<IDamageable>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void Launch(BoomerangGun sourceGun, Transform ownerRoot, Transform target, Vector3 dir, BoomerangSettings s)
    {
        gun = sourceGun;
        owner = ownerRoot;
        catchTarget = target;
        direction = dir.normalized;
        settings = s;
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        flightTime += dt;

        if (!returning)
        {
            // Ida: curva lateral suave
            direction = Quaternion.AngleAxis(settings.curveStrength * dt, Vector3.up) * direction;
            if (distanceTravelled >= settings.outwardDistance) StartReturn();
        }
        else
        {
            returnTime += dt;
            Vector3 toTarget = catchTarget.position - rb.position;

            if (toTarget.magnitude <= settings.catchDistance)
            {
                Catch();
                return;
            }

            // Gira cada vez más rápido para que nunca se quede orbitando al jugador
            float turn = settings.returnTurnSpeed * (1f + returnTime) * Mathf.Deg2Rad * dt;
            direction = Vector3.RotateTowards(direction, toTarget.normalized, turn, 0f);
        }

        if (flightTime >= settings.maxFlightTime || catchTarget == null)
        {
            Catch();
            return;
        }

        Vector3 step = direction * settings.speed * dt;
        distanceTravelled += step.magnitude;
        rb.MovePosition(rb.position + step);
        rb.MoveRotation(Quaternion.LookRotation(direction));
    }

    private void Update()
    {
        if (model != null) model.Rotate(spinAxis, spinSpeed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (owner != null && other.transform.IsChildOf(owner)) return;

        IDamageable target = other.GetComponentInParent<IDamageable>();
        if (target != null)
        {
            if (hitThisPass.Add(target))
            {
                Vector3 point = other.bounds.ClosestPoint(rb.position);
                target.TakeDamage(settings.damage, point, direction);
                SpawnHitEffect(point);
            }
            return;
        }

        // Si choca con una pared a la ida, empieza a volver
        if (!other.isTrigger && !returning)
        {
            SpawnHitEffect(other.bounds.ClosestPoint(rb.position));
            StartReturn();
        }
    }

    private void StartReturn()
    {
        returning = true;
        hitThisPass.Clear(); // a la vuelta puede volver a golpear
    }

    private void SpawnHitEffect(Vector3 point)
    {
        if (hitEffectPrefab == null) return;
        ParticleSystem fx = Instantiate(hitEffectPrefab, point, Quaternion.LookRotation(-direction));
        Destroy(fx.gameObject, hitEffectLifetime);
    }

    private void Catch()
    {
        if (gun != null) gun.OnBoomerangReturned();
        Destroy(gameObject);
    }
}
