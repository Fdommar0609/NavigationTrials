using UnityEngine;
using YourNamespaceHere;

/// <summary>
/// Cámara estilo Crash Bandicoot adaptada a niveles lineales y abiertos.
/// Se coloca en la Main Camera (NO debe ser hija del personaje).
/// </summary>
public class CrashCamera : MonoBehaviour
{
    [Header("Objetivo")]
    [Tooltip("El personaje. Si se deja vacío busca el que tenga PlayerMovement.")]
    [SerializeField] private Transform target;

    [Header("Seguimiento")]
    [Tooltip("Suavizado hacia delante/atrás. Más bajo = más pegada al personaje.")]
    [SerializeField] private float zSmoothTime = 0.15f;
    [Tooltip("Suavizado de la altura al cambiar de suelo.")]
    [SerializeField] private float ySmoothTime = 0.4f;
    [Tooltip("0 = fija en X (pasillo estrecho). 1 = sigue totalmente al jugador en X (ideal para el Nivel 3 abierto).")]
    [SerializeField, Range(0f, 1f)] private float lateralFollow = 0.6f;
    [SerializeField] private float xSmoothTime = 0.25f;

    [Header("Opciones de Nivel")]
    [Tooltip("Si se desactiva, la cámara nunca retrocede (scroll solo hacia delante).")]
    [SerializeField] private bool canMoveBackwards = true;
    [Tooltip("Si la distancia es mayor que esta (ej. al reaparecer), la cámara salta directamente.")]
    [SerializeField] private float snapDistance = 12f;

    private CharacterController targetController;
    private Vector3 offset;
    private float baseX;
    private Quaternion fixedRotation;
    private float groundY;
    private float xVel, yVel, zVel;

    private void Awake()
    {
        if (transform.parent != null) transform.SetParent(null, true);
    }

    private void Start()
    {
        if (target == null)
        {
            RobotMovement player = FindFirstObjectByType<RobotMovement>();
            if (player != null) target = player.transform;
        }

        if (target == null)
        {
            Debug.LogWarning("CrashCamera: no se encontró ningún objetivo con PlayerMovement.");
            enabled = false;
            return;
        }

        targetController = target.GetComponent<CharacterController>();

        // La posición y rotación inicial en la escena definen el encuadre
        offset = transform.position - target.position;
        baseX = transform.position.x;
        fixedRotation = transform.rotation;
        groundY = target.position.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Solo actualizamos la altura cuando el personaje pisa el suelo
        if (targetController == null || targetController.isGrounded)
        {
            groundY = target.position.y;
        }

        Vector3 pos = transform.position;

        float desiredZ = target.position.z + offset.z;
        float desiredY = groundY + offset.y;
        float desiredX = Mathf.Lerp(baseX, target.position.x + offset.x, lateralFollow);

        if (!canMoveBackwards) desiredZ = Mathf.Max(desiredZ, pos.z);

        Vector3 desiredPos = new Vector3(desiredX, desiredY, desiredZ);

        if (Vector3.Distance(pos, desiredPos) > snapDistance)
        {
            // Salto brusco (reaparición / teletransporte)
            pos = desiredPos;
            xVel = yVel = zVel = 0f;
        }
        else
        {
            pos.z = Mathf.SmoothDamp(pos.z, desiredZ, ref zVel, zSmoothTime);
            pos.y = Mathf.SmoothDamp(pos.y, desiredY, ref yVel, ySmoothTime);
            pos.x = Mathf.SmoothDamp(pos.x, desiredX, ref xVel, xSmoothTime);
        }

        transform.SetPositionAndRotation(pos, fixedRotation);
    }
}