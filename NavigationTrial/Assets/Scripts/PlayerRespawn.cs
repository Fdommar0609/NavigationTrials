using System.Collections;
using UnityEngine;

namespace YourNamespaceHere
{
    /// <summary>
    /// Gestiona la muerte y reaparición del jugador. Va en el mismo objeto que RobotMovement.
    /// Guarda el último checkpoint, espera una pequeña pausa y recoloca al personaje.
    /// </summary>
    [RequireComponent(typeof(RobotMovement))]
    [RequireComponent(typeof(CharacterController))]
    public class PlayerRespawn : MonoBehaviour
    {
        [Header("Reaparición")]
        [Tooltip("Pausa (segundos) entre la muerte y la reaparición.")]
        [SerializeField] private float respawnDelay = 1.5f;
        [Tooltip("Pequeña altura extra al reaparecer para no quedar dentro del suelo.")]
        [SerializeField] private float spawnHeightOffset = 0.1f;

        private RobotMovement movement;
        private CharacterController controller;

        private Vector3 checkpointPosition;
        private Quaternion checkpointRotation;

        public bool IsRespawning { get; private set; }

        private void Awake()
        {
            movement = GetComponent<RobotMovement>();
            controller = GetComponent<CharacterController>();

            // Por defecto reaparece donde empieza el nivel
            checkpointPosition = transform.position;
            checkpointRotation = transform.rotation;
        }

        /// <summary>Guarda un nuevo punto de reaparición (lo llama el Checkpoint).</summary>
        public void SetCheckpoint(Vector3 position, Quaternion rotation)
        {
            checkpointPosition = position;
            checkpointRotation = rotation;
        }

        /// <summary>Mata al jugador y lo hace reaparecer tras la pausa.</summary>
        public void Kill(bool playDeathAnimation = true)
        {
            if (IsRespawning) return;
            StartCoroutine(RespawnRoutine(playDeathAnimation));
        }

        private IEnumerator RespawnRoutine(bool playDeathAnimation)
        {
            IsRespawning = true;
            movement.Die(playDeathAnimation);

            yield return new WaitForSeconds(respawnDelay);

            // El CharacterController hay que desactivarlo para poder teletransportar
            controller.enabled = false;
            transform.SetPositionAndRotation(
                checkpointPosition + Vector3.up * spawnHeightOffset,
                checkpointRotation);
            controller.enabled = true;

            movement.Revive();
            IsRespawning = false;
        }
    }
}
