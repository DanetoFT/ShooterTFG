using UnityEngine;

/// <summary>
/// Retroceso de cámara. Ponlo en un objeto vacío "RecoilPivot" entre el objeto
/// que controla la rotación vertical de la cámara y la propia cámara:
///   CameraPitch (tu script de ratón) -> RecoilPivot (este script) -> Main Camera
/// Así no se pelea con tu script de mirar.
/// </summary>
public class CameraRecoil : MonoBehaviour
{
    [Tooltip("Qué rápido llega la cámara al retroceso")]
    [SerializeField] private float snappiness = 15f;
    [Tooltip("Qué rápido vuelve la cámara a su sitio")]
    [SerializeField] private float returnSpeed = 6f;

    private Vector3 targetRotation;
    private Vector3 currentRotation;

    private void Update()
    {
        targetRotation = Vector3.Lerp(targetRotation, Vector3.zero, returnSpeed * Time.deltaTime);
        currentRotation = Vector3.Lerp(currentRotation, targetRotation, snappiness * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(currentRotation);
    }

    /// <param name="vertical">Grados hacia arriba.</param>
    /// <param name="horizontal">Grados máximos aleatorios a los lados.</param>
    public void AddRecoil(float vertical, float horizontal)
    {
        targetRotation += new Vector3(-vertical, Random.Range(-horizontal, horizontal), 0f);
    }
}
