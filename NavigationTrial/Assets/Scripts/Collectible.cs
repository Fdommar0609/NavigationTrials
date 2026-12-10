using System;
using UnityEngine;

namespace YourNamespaceHere
{
    /// <summary>
    /// Coleccionable (diamante). Desaparece al recogerlo el jugador. Los enemigos no lo recogen.
    /// Necesita un collider con Is Trigger.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Collectible : MonoBehaviour
    {
        [SerializeField] private int value = 1;

        /// <summary>
        /// Se lanza al recoger uno. De momento nadie lo escucha; más adelante
        /// un contador de UI o de puntuación se suscribirá aquí.
        /// </summary>
        public static event Action<int> OnCollected;

        private bool collected;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected) return;

            // Solo el jugador (los enemigos no tienen RobotMovement)
            if (other.GetComponentInParent<RobotMovement>() == null) return;

            collected = true;
            OnCollected?.Invoke(value);
            Destroy(gameObject);
        }
    }
}
