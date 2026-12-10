using UnityEngine;

namespace YourNamespaceHere
{
    /// <summary>
    /// Zona que mata al jugador al entrar (agujeros, lava, etc.). Necesita un collider con Is Trigger.
    /// Solo afecta al objeto que tenga PlayerRespawn, es decir, no a los enemigos.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class KillZone : MonoBehaviour
    {
        [Tooltip("Actívalo para zonas donde quieras ver la animación de muerte (lava, electricidad). " +
                 "Déjalo desactivado en agujeros: el jugador simplemente cae.")]
        [SerializeField] private bool playDeathAnimation = false;

        private void Reset()
        {
            // Se ejecuta al añadir el componente en el editor
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerRespawn player = other.GetComponentInParent<PlayerRespawn>();
            if (player != null)
            {
                player.Kill(playDeathAnimation);
            }
        }

        private void OnDrawGizmos()
        {
            Collider col = GetComponent<Collider>();
            if (col == null) return;

            Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
            Gizmos.matrix = transform.localToWorldMatrix;
            if (col is BoxCollider box) Gizmos.DrawCube(box.center, box.size);
        }
    }
}
