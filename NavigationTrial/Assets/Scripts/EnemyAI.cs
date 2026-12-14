using UnityEngine;
using UnityEngine.AI;
using YourNamespaceHere;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    // Variable global sencilla para que el Power-up de Sigilo afecte a todos los enemigos
    public static bool IsPlayerInStealth = false;

    [Header("Objetivo")]
    [Tooltip("Si se deja vacío, buscará automáticamente al jugador.")]
    [SerializeField] private Transform player;

    [Header("Comportamiento y Detección")]
    [Tooltip("Actívalo para el Behemoth en el Nivel 2 (te persigue siempre sin importar la distancia).")]
    [SerializeField] private bool alwaysChase = false;
    [Tooltip("Distancia a la que detecta al jugador.")]
    [SerializeField] private float detectionRadius = 12f;
    [Tooltip("Multiplicador de visión cuando el jugador usa Sigilo (0.25 = reduce el rango al 25%).")]
    [SerializeField, Range(0.05f, 1f)] private float stealthMultiplier = 0.25f;

    [Header("Patrulla (Opcional)")]
    [Tooltip("Puntos entre los que camina si no ve al jugador. Si está vacío, se queda quieto en su puesto.")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float waypointTolerance = 1.2f;

    private Animator animator;
    private NavMeshAgent agent;
    private Vector3 startPosition;
    private int currentPatrolIndex = 0;

    // Variables para el Power-up de Señuelo
    private Transform decoyTarget;
    private float decoyTimer = 0f;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        startPosition = transform.position;
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        if (player == null)
        {
            RobotMovement foundPlayer = FindFirstObjectByType<RobotMovement>();
            if (foundPlayer != null) player = foundPlayer.transform;
        }
    }

    private void Update()
    {
        if (player == null || !agent.isOnNavMesh) return;
        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }

        // 1. PRIORIDAD MÁXIMA: ¿Hay un señuelo activo distrayendo a este enemigo?
        if (decoyTimer > 0f)
        {
            decoyTimer -= Time.deltaTime;
            if (decoyTarget != null)
            {
                agent.SetDestination(decoyTarget.position);
                return; // Ignora al jugador mientras dura el señuelo
            }
        }

        // 2. CÁLCULO DE VISIÓN (afectado por el Power-up de Sigilo)
        float currentRadius = IsPlayerInStealth ? detectionRadius * stealthMultiplier : detectionRadius;
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // 3. DECISIÓN: ¿Perseguir o Patrullar?
        if (alwaysChase || distanceToPlayer <= currentRadius)
        {
            agent.SetDestination(player.position);
        }
        else
        {
            Patrol();
        }
    }

    private void Patrol()
    {
        // Si tiene puntos de patrulla asignados, va de uno a otro en bucle
        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            Transform targetWaypoint = patrolPoints[currentPatrolIndex];
            agent.SetDestination(targetWaypoint.position);

            if (!agent.pathPending && agent.remainingDistance <= waypointTolerance)
            {
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
            }
        }
        else
        {
            // Si no tiene puntos, vuelve a su posición inicial
            agent.SetDestination(startPosition);
        }
    }

    /// <summary>
    /// Llama a este método desde tu caja de Señuelo para distraer a los enemigos cercanos.
    /// </summary>
    public static void TriggerDecoy(Transform decoyTransform, float effectRadius, float duration)
    {
        EnemyAI[] allEnemies = FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
        foreach (EnemyAI enemy in allEnemies)
        {
            if (Vector3.Distance(enemy.transform.position, decoyTransform.position) <= effectRadius)
            {
                enemy.decoyTarget = decoyTransform;
                enemy.decoyTimer = duration;
            }
        }
    }

    // Dibuja el radio de detección en la ventana Scene para que puedas ajustarlo a ojo
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = IsPlayerInStealth ? Color.cyan : Color.yellow;
        float radius = Application.isPlaying && IsPlayerInStealth
            ? detectionRadius * stealthMultiplier
            : detectionRadius;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}