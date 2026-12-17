using UnityEngine;

public class Box : MonoBehaviour
{
    [Header("Configuración de Recompensa")]
    [Tooltip("Arrastra aquí el prefab 4SideDiamond (1) Variant")]
    public GameObject prefabDiamante;
    public int cantidadDiamantes = 1;
    public float alturaAparicion = 0.5f;

    [Header("Configuración de Salto (Estilo Crash)")]
    [Tooltip("Fuerza con la que el jugador rebota al pisar la caja")]
    public float fuerzaReboteJugador = 8f;
    [Tooltip("Qué tan arriba debe estar el jugador respecto al centro de la caja para contar como pisotón")]
    public float margenSuperior = 0.3f;

    [Header("Efectos de Rotura")]
    [Tooltip("Arrastra aquí el prefab BoxBroken 1")]
    public GameObject prefabCajaRota;
    public AudioClip sonidoRotura;
    [SerializeField] private BridgeMovement puente;


    private bool estaRota = false;

    // 1. DETECTAR SALTO ENCIMA DE LA CAJA
    // CharacterController dispara OnControllerColliderHit en el jugador, 
    // pero también activa OnCollisionStay/Enter si la caja tiene Rigidbody.
    private void OnCollisionEnter(Collision collision)
    {
        if (estaRota) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            VerificarSaltoEncima(collision.gameObject);
        }
    }

    // Este método público también puede ser llamado desde el CharacterController del jugador
    public void VerificarSaltoEncima(GameObject jugador)
    {
        if (estaRota) return;

        // Comprobamos si los pies del jugador están por encima del centro de la caja
        float posicionYJugador = jugador.transform.position.y;
        float centroYCaja = transform.position.y;

        if (posicionYJugador > centroYCaja + margenSuperior)
        {
            // Hacer rebotar al jugador hacia arriba si tiene CharacterController o Rigidbody
            RebotarJugador(jugador);
            RomperCaja();
        }
    }

    private void RebotarJugador(GameObject jugador)
    {
        // Si tu script RobotMovement tiene una variable pública de velocidad vertical (ej. velocity.y),
        // lo ideal es asignarla aquí. Si no, intentamos empujarlo con el CharacterController:
        CharacterController cc = jugador.GetComponent<CharacterController>();
        if (cc != null)
        {
            // Nota: Para un rebote suave con CharacterController, lo ideal es llamar a un método
            // en tu script RobotMovement, por ejemplo:
            // jugador.GetComponent<YourNamespaceHere.RobotMovement>().Rebotar(fuerzaReboteJugador);
            cc.Move(Vector3.up * 0.2f);
        }
    }

    // 2. MÉTODO PÚBLICO PARA ROMPER POR ATAQUE
    public void RecibirAtaque()
    {
        if (estaRota) return;
        RomperCaja();
    }

    private void RomperCaja()
    {
        if (puente != null)
        {
            puente.ActivarPuente();
        }
        estaRota = true;

        // 1. Instanciar la caja rota en la misma posición y rotación
        if (prefabCajaRota != null)
        {
            Instantiate(prefabCajaRota, transform.position, transform.rotation);
        }

        // 2. Soltar los diamantes
        if (prefabDiamante != null)
        {
            for (int i = 0; i < cantidadDiamantes; i++)
            {
                Vector3 posicionSpawn = transform.position + Vector3.up * alturaAparicion;
                Instantiate(prefabDiamante, posicionSpawn, prefabDiamante.transform.rotation);
            }
        }

        // 3. Reproducir sonido
        if (sonidoRotura != null)
        {
            AudioSource.PlayClipAtPoint(sonidoRotura, transform.position);
        }

        // 4. Destruir la caja entera
        Destroy(transform.root.gameObject);
    }


}
