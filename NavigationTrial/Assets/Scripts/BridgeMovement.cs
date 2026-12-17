using System.Collections;
using UnityEngine;
using Unity.AI.Navigation; // Obligatorio para AI Navigation 2.0

public class BridgeMovement : MonoBehaviour
{
    [Header("Movimiento del Puente")]
    [Tooltip("Pon aquí la rotación que anotaste cuando el puente estaba plano.")]
    [SerializeField] private Vector3 rotacionFinal = Vector3.zero;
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
        Quaternion objetivo = Quaternion.Euler(rotacionFinal);

        // Baja el puente suavemente hasta llegar a su posición plana
        while (Quaternion.Angle(transform.rotation, objetivo) > 0.5f)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                objetivo,
                velocidadCaida * Time.deltaTime
            );
            yield return null;
        }

        // Asegura que quede perfectamente plano
        transform.rotation = objetivo;

        // Actualiza la posición física del collider antes de hornear
        Physics.SyncTransforms();

        // Runtime Baking: recalcula el NavMesh para que el enemigo ya vea el puente
        foreach (NavMeshSurface surface in navMeshSurfaces)
        {
            if (surface != null)
            {
                surface.BuildNavMesh();
            }
        }
    }
}