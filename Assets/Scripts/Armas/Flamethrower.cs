using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lanzallamas: cada "tick" (Fire Rate) hace daño a todo lo que esté dentro de un cono,
/// comprobando con un raycast que no haya una pared en medio.
/// Las llamas son un Particle System en bucle que se enciende al disparar y se apaga al soltar.
/// La munición funciona como combustible: se gasta 1 por tick.
/// </summary>
public class Flamethrower : HitscanGun
{
    [Header("Lanzallamas")]
    [Tooltip("Apertura total del cono en grados")]
    [SerializeField, Range(5f, 120f)] private float coneAngle = 35f;
    [Tooltip("Partículas de las llamas (Looping activado, hijo del arma)")]
    [SerializeField] private ParticleSystem flames;
    [Tooltip("Tiempo mínimo entre efectos de impacto")]
    [SerializeField] private float impactEffectInterval = 0.2f;

    private readonly Collider[] buffer = new Collider[32];
    private readonly HashSet<IDamageable> damagedThisTick = new HashSet<IDamageable>();
    private float lastFireTime = -10f;
    private float nextImpactFxTime;

    private void Reset()
    {
        automatic = true;
        fireRate = 0.1f;
        maxAmmo = 80;
        damage = 4f;
        range = 7f;
        recoilVertical = 0f;
        recoilHorizontal = 0f;
    }

    protected override void Fire()
    {
        lastFireTime = Time.time;
        if (flames != null && !flames.isEmitting) flames.Play(true);

        Vector3 origin = aimOrigin.position;
        Vector3 forward = aimOrigin.forward;
        bool spawnFx = Time.time >= nextImpactFxTime;
        damagedThisTick.Clear();

        int count = Physics.OverlapSphereNonAlloc(origin, range, buffer, hitMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            Collider col = buffer[i];
            if (owner != null && col.transform.IsChildOf(owner)) continue;

            IDamageable target = col.GetComponentInParent<IDamageable>();
            if (target == null || damagedThisTick.Contains(target)) continue;

            Vector3 point = col.bounds.ClosestPoint(origin);
            Vector3 toTarget = point - origin;
            float distance = toTarget.magnitude;
            Vector3 dir = distance > 0.001f ? toTarget / distance : forward;

            // ¿Está dentro del cono?
            if (Vector3.Angle(forward, dir) > coneAngle * 0.5f) continue;

            // Raycast de línea de visión: si choca con otra cosa antes, hay una pared en medio
            if (Physics.Raycast(origin, dir, out RaycastHit hit, distance, hitMask, QueryTriggerInteraction.Ignore)
                && hit.collider.GetComponentInParent<IDamageable>() != target)
                continue;

            damagedThisTick.Add(target);
            target.TakeDamage(damage, point, dir);
            if (spawnFx) SpawnImpact(point, -dir);
        }

        // Efecto de impacto también en paredes/suelo delante
        if (spawnFx && Physics.Raycast(origin, forward, out RaycastHit wallHit, range, hitMask, QueryTriggerInteraction.Ignore))
            SpawnImpact(wallHit.point, wallHit.normal);

        if (spawnFx) nextImpactFxTime = Time.time + impactEffectInterval;
    }

    private void Update()
    {
        // Si se deja de disparar, se apagan las llamas
        if (flames != null && flames.isEmitting && Time.time - lastFireTime > fireRate * 1.5f)
            flames.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private void OnDisable()
    {
        if (flames != null) flames.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
