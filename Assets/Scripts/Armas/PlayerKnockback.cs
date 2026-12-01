using UnityEngine;

/// <summary>
/// Recibe empujones (p. ej. el de la escopeta). Ponlo en la raíz del jugador.
/// Funciona con Rigidbody o con CharacterController.
/// </summary>
public class PlayerKnockback : MonoBehaviour
{
    [Header("Detección de suelo")]
    [Tooltip("Capas que cuentan como suelo. Quita la capa del jugador")]
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float groundCheckDistance = 0.15f;

    [Header("Solo con CharacterController")]
    [Tooltip("Frenado del empujón en el suelo")]
    [SerializeField] private float groundDrag = 8f;
    [Tooltip("Frenado del empujón en el aire")]
    [SerializeField] private float airDrag = 1.5f;

    private Rigidbody rb;
    private CharacterController controller;
    private Collider col;
    private Vector3 externalVelocity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<CharacterController>();
        col = GetComponent<Collider>();
    }

    public bool IsGrounded
    {
        get
        {
            if (controller != null) return controller.isGrounded;
            if (col == null) return true;

            Bounds b = col.bounds;
            return Physics.Raycast(b.center, Vector3.down, b.extents.y + groundCheckDistance,
                                   groundMask, QueryTriggerInteraction.Ignore);
        }
    }

    /// <summary>Añade un cambio de velocidad instantáneo (m/s).</summary>
    public void Apply(Vector3 velocityChange)
    {
        if (rb != null && !rb.isKinematic)
            rb.AddForce(velocityChange, ForceMode.VelocityChange);
        else if (controller != null)
            externalVelocity += velocityChange;
    }

    private void Update()
    {
        if (controller == null || externalVelocity.sqrMagnitude < 0.0001f) return;

        controller.Move(externalVelocity * Time.deltaTime);

        bool grounded = controller.isGrounded;
        externalVelocity = Vector3.Lerp(externalVelocity, Vector3.zero, (grounded ? groundDrag : airDrag) * Time.deltaTime);
        if (grounded && externalVelocity.y < 0f) externalVelocity.y = 0f;
    }
}
