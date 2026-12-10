using UnityEngine;

namespace YourNamespaceHere
{
    /// <summary>
    /// Cámara estilo Crash Bandicoot: va sobre un "raíl" recto siguiendo al jugador en Z (adelante / atrás),
    /// sin moverse hacia los lados y sin girar. La rotación se queda como la dejes en el editor.
    /// La altura sigue al último suelo pisado, así que no sube y baja con cada salto
    /// ni se hunde cuando el jugador cae a un agujero.
    /// Se coloca en la cámara (Main Camera), que NO debe ser hija del personaje.
    /// </summary>
    public class CrashCamera : MonoBehaviour
    {
        [Header("Objetivo")]
        [Tooltip("El personaje. Si se deja vacío busca el que tenga RobotMovement.")]
        [SerializeField] private Transform target;

        [Header("Seguimiento")]
        [Tooltip("Suavizado hacia delante/atrás. Más bajo = más pegada al personaje.")]
        [SerializeField] private float zSmoothTime = 0.15f;
        [Tooltip("Suavizado de la altura al cambiar de suelo.")]
        [SerializeField] private float ySmoothTime = 0.5f;
        [Tooltip("0 = no se mueve hacia los lados (como Crash). 1 = sigue al personaje en X.")]
        [SerializeField, Range(0f, 1f)] private float lateralFollow = 0f;
        [SerializeField] private float xSmoothTime = 0.3f;
        [Tooltip("Si se desactiva, la cámara nunca retrocede (scroll solo hacia delante).")]
        [SerializeField] private bool canMoveBackwards = true;
        [Tooltip("Si la distancia en Z es mayor que esta (p. ej. al reaparecer), la cámara salta directamente.")]
        [SerializeField] private float snapDistance = 10f;

        private CharacterController targetController;
        private Vector3 offset;          // distancia inicial cámara - personaje
        private float baseX;             // X fija del raíl
        private Quaternion fixedRotation;
        private float groundY;           // altura del último suelo pisado
        private float xVel, yVel, zVel;

        private void Awake()
        {
            // Por seguridad: si la cámara sigue siendo hija del personaje, la sacamos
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
                Debug.LogWarning("CrashCamera: no hay objetivo asignado.");
                enabled = false;
                return;
            }

            targetController = target.GetComponent<CharacterController>();

            // La posición y rotación que dejes en el editor definen el encuadre
            offset = transform.position - target.position;
            baseX = transform.position.x;
            fixedRotation = transform.rotation;
            groundY = target.position.y;
        }

        private void LateUpdate()
        {
            // Solo actualizamos la altura de referencia cuando el personaje pisa suelo
            if (targetController == null || targetController.isGrounded)
            {
                groundY = target.position.y;
            }

            Vector3 pos = transform.position;

            float desiredZ = target.position.z + offset.z;
            float desiredY = groundY + offset.y;
            float desiredX = Mathf.Lerp(baseX, target.position.x + offset.x, lateralFollow);

            if (!canMoveBackwards) desiredZ = Mathf.Max(desiredZ, pos.z);

            if (Mathf.Abs(desiredZ - pos.z) > snapDistance)
            {
                // Salto brusco (reaparición): colocamos la cámara directamente
                pos = new Vector3(desiredX, desiredY, desiredZ);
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
}
