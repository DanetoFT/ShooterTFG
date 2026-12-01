using UnityEngine;

[System.Serializable]
public struct BoomerangSettings
{
    [Tooltip("Velocidad de vuelo (m/s)")]
    public float speed;
    [Tooltip("Distancia que recorre antes de empezar a volver")]
    public float outwardDistance;
    [Tooltip("Curva lateral a la ida (grados/s). Negativo = hacia la izquierda")]
    public float curveStrength;
    [Tooltip("Velocidad de giro al volver (grados/s). Más alto = giro más cerrado")]
    public float returnTurnSpeed;
    public float damage;
    [Tooltip("Distancia a la que se recoge al volver")]
    public float catchDistance;
    [Tooltip("Tiempo máximo en el aire antes de recogerlo sí o sí")]
    public float maxFlightTime;

    public static BoomerangSettings Default => new BoomerangSettings
    {
        speed = 20f,
        outwardDistance = 12f,
        curveStrength = 40f,
        returnTurnSpeed = 300f,
        damage = 25f,
        catchDistance = 1.2f,
        maxFlightTime = 6f
    };
}

/// <summary>
/// Boomerang: lo lanza hacia delante, hace una curva y vuelve a la mano.
/// No se puede volver a lanzar hasta que vuelve. Cada lanzamiento gasta 1 de munición.
/// </summary>
public class BoomerangGun : Gun
{
    [Header("Boomerang")]
    [SerializeField] private BoomerangProjectile boomerangPrefab;
    [Tooltip("Punto de lanzamiento y de recogida (la mano)")]
    [SerializeField] private Transform throwPoint;
    [Tooltip("Modelo del boomerang en la mano; se oculta mientras está en el aire")]
    [SerializeField] private GameObject heldModel;
    [SerializeField] private BoomerangSettings settings = BoomerangSettings.Default;

    private BoomerangProjectile activeBoomerang;

    protected override bool CanFire() => activeBoomerang == null;

    // Con el último lanzamiento esperamos a que vuelva antes de girar la ruleta
    protected override bool NotifyDepletionOnLastShot => false;

    private void Reset()
    {
        automatic = false;
        fireRate = 0.3f;
        maxAmmo = 5;
    }

    protected override void Fire()
    {
        Transform hand = throwPoint != null ? throwPoint : aimOrigin;
        Vector3 spawnPos = throwPoint != null ? throwPoint.position : aimOrigin.position + aimOrigin.forward;

        activeBoomerang = Instantiate(boomerangPrefab, spawnPos, Quaternion.LookRotation(aimOrigin.forward));
        activeBoomerang.Launch(this, owner, hand, aimOrigin.forward, settings);

        if (heldModel != null) heldModel.SetActive(false);
    }

    /// <summary>Lo llama el proyectil al volver a la mano.</summary>
    public void OnBoomerangReturned()
    {
        activeBoomerang = null;
        if (heldModel != null) heldModel.SetActive(true);
        if (CurrentAmmo <= 0) NotifyAmmoDepleted();
    }

    private void OnDisable()
    {
        if (activeBoomerang != null) Destroy(activeBoomerang.gameObject);
        activeBoomerang = null;
        if (heldModel != null) heldModel.SetActive(true);
    }
}
