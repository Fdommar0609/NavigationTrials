using System.Collections;
using UnityEngine;
using Unity.AI.Navigation;

public class BridgeMovement : MonoBehaviour
{
    [Header("Movimiento del Puente")]
    [Tooltip("Grados que gira el puente al caer. Ej: (90, 0, 0) o (-90, 0, 0). Si va al revés, cámbiale el signo.")]
    [SerializeField] private Vector3 anguloDeGiro = new Vector3(90f, 0f, 0f);
    [Tooltip("Velocidad a la que baja el puente (grados por segundo).")]
    [SerializeField] private float velocidadCaida = 90f;

    [Header("Runtime Baking")]
    [Tooltip("Arrastra aquí tu NavMeshSurface (el del Behemoth y, si hay, el del Scout).")]
    [SerializeField] private NavMeshSurface[] navMeshSurfaces;

    private bool yaActivado = false;

    public void ActivarPuente()
    {
        if (yaActivado) return;
        yaActivado = true;
        StartCoroutine(BajarYHornear());
    }

    private IEnumerator BajarYHornear()
    {
        // Calcula la rotación objetivo sumando el ángulo a la rotación local actual
        Quaternion objetivo = transform.localRotation * Quaternion.Euler(anguloDeGiro);

        while (Quaternion.Angle(transform.localRotation, objetivo) > 0.5f)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                objetivo,
                velocidadCaida * Time.deltaTime
            );
            yield return null;
        }

        transform.localRotation = objetivo;

        // Actualiza los colliders antes de hornear el NavMesh
        Physics.SyncTransforms();

        foreach (NavMeshSurface surface in navMeshSurfaces)
        {
            if (surface != null)
            {
                surface.BuildNavMesh();
            }
        }
    }
}