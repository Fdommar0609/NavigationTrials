using UnityEngine;

namespace YourNamespaceHere
{
    /// <summary>
    /// Punto de control. Es un trigger invisible: al tocarlo el jugador, ese punto pasa a ser donde reaparece.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Checkpoint : MonoBehaviour
    {
        [Tooltip("Hijo vacío que marca dónde y hacia dónde reaparece el jugador. " +
                 "Si se deja vacío usa la posición y rotación de este objeto.")]
        [SerializeField] private Transform spawnPoint;

        private bool activated;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (activated) return;

            PlayerRespawn player = other.GetComponentInParent<PlayerRespawn>();
            if (player == null) return;

            Transform point = spawnPoint != null ? spawnPoint : transform;
            player.SetCheckpoint(point.position, point.rotation);
            activated = true;

            Debug.Log($"Checkpoint activado: {name}");
        }

        private void OnDrawGizmos()
        {
            // Zona del trigger (verde)
            Collider col = GetComponent<Collider>();
            if (col is BoxCollider box)
            {
                Gizmos.color = new Color(0f, 1f, 0f, 0.25f);
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawCube(box.center, box.size);
            }

            // Punto de reaparición (azul)
            Transform point = spawnPoint != null ? spawnPoint : transform;
            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(point.position, 0.3f);
            Gizmos.DrawRay(point.position, point.forward);
        }
    }
}
