using System.Collections;
using UnityEngine;

/// <summary>
/// Ruleta de armas basada en animaciones (sin físicas).
/// Animator necesario:
///   Parámetros: Trigger "Spin", Trigger "Stop", Int "Result"
///   Estados:    Idle, Spinning (loop), Stop_0 ... Stop_5 (sin loop, acaban en el color correspondiente)
///   Transiciones:
///     Any State -> Spinning        (Spin, sin Exit Time, "Can Transition To Self" desactivado)
///     Spinning  -> Stop_N          (Stop + Result Equals N, sin Exit Time)
/// </summary>
public class WeaponRoulette : MonoBehaviour
{
    [Header("Armas (mismo orden que los colores de la ruleta)")]
    [Tooltip("0 Rojo, 1 Azul, 2 Naranja, 3 Amarillo, 4 Morado, 5 Verde")]
    [SerializeField] private Gun[] guns = new Gun[6];

    [Header("Animación")]
    [SerializeField] private Animator animator;
    [SerializeField] private float spinDuration = 2f;   // cuánto tiempo gira rápido
    [SerializeField] private float stopDuration = 1f;   // duración de los clips Stop_N
    [SerializeField] private float respinDelay = 0.5f;  // pausa tras vaciar el cargador
    [SerializeField] private bool spinOnStart = true;

    [Header("Efectos")]
    [SerializeField] private ParticleSystem confetti;

    private static readonly int SpinHash = Animator.StringToHash("Spin");
    private static readonly int StopHash = Animator.StringToHash("Stop");
    private static readonly int ResultHash = Animator.StringToHash("Result");

    public Gun CurrentGun { get; private set; }
    public bool IsSpinning { get; private set; }

    /// <summary>Solo se puede girar si no está girando y no hay arma equipada.</summary>
    public bool CanSpin => !IsSpinning && CurrentGun == null;

    private void Start()
    {
        foreach (Gun gun in guns)
            if (gun != null) gun.Unequip();

        if (spinOnStart) Spin();
    }

    public void Spin()
    {
        if (!CanSpin) return;
        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        IsSpinning = true;

        // Random.Range con int excluye el máximo: devuelve 0..5 (equivale a tu 1..6)
        int result = Random.Range(0, guns.Length);

        animator.SetInteger(ResultHash, result);
        animator.ResetTrigger(StopHash);
        animator.SetTrigger(SpinHash);
        yield return new WaitForSeconds(spinDuration);

        // Si el trigger Spin no se consumió (p. ej. el Animator ya empezaba en Spinning),
        // seguiría "cargado" y Any State lo dispararía nada más entrar en Stop_N.
        animator.ResetTrigger(SpinHash);
        animator.SetTrigger(StopHash);
        yield return new WaitForSeconds(stopDuration);

        IsSpinning = false;
        GiveGun(result);
    }

    private void GiveGun(int index)
    {
        CurrentGun = guns[index];
        CurrentGun.OnAmmoDepleted += HandleAmmoDepleted;
        CurrentGun.Equip();
        PlayConfetti(CurrentGun.WeaponColor);
    }

    private void HandleAmmoDepleted(Gun gun)
    {
        gun.OnAmmoDepleted -= HandleAmmoDepleted;
        StartCoroutine(RespinRoutine(gun));
    }

    private IEnumerator RespinRoutine(Gun gun)
    {
        yield return new WaitForSeconds(respinDelay);
        gun.Unequip();
        CurrentGun = null;
        Spin();
    }

    private void PlayConfetti(Color color)
    {
        if (confetti == null) return;

        // Un solo sistema: se cambia el color antes de reproducirlo.
        // Dos tonos del mismo color (base y aclarado) para que no quede plano.
        ParticleSystem.MainModule main = confetti.main;
        main.startColor = new ParticleSystem.MinMaxGradient(color, Color.Lerp(color, Color.white, 0.4f));

        confetti.Clear();
        confetti.Play();
    }

    private void OnValidate()
    {
        if (guns != null && guns.Length != 6)
            Debug.LogWarning($"{name}: la ruleta tiene 6 colores, pero el array tiene {guns.Length} armas.", this);
    }
}
