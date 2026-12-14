using UnityEngine;

public class DetectorBox : MonoBehaviour
{
    [Header("Configuración de Ataque")]
    public float radioAtaque = 1.5f;
    public Vector3 desplazamientoAtaque = new Vector3(0, 1f, 0.8f);
    public LayerMask capaCajas;

    private Animator animador;

    private void Start()
    {
        animador = GetComponent<Animator>();
    }

    private void Update()
    {
        // Detecta si se pulsa el botón de ataque (clic izquierdo o botón Fire1 por defecto)
        // O si el Animator está reproduciendo el estado "BasicAttack"
        bool atacando = Input.GetButtonDown("Fire1") || 
                        (animador != null && animador.GetCurrentAnimatorStateInfo(0).IsName("BasicAttack"));

        if (atacando)
        {
            EjecutarAtaqueCajas();
        }
    }

    private void EjecutarAtaqueCajas()
    {
        // Calcula el punto frente al robot donde golpea el ataque
        Vector3 puntoGolpe = transform.TransformPoint(desplazamientoAtaque);

        // Busca todas las cajas dentro del radio del golpe
        Collider[] objetosGolpeados = Physics.OverlapSphere(puntoGolpe, radioAtaque, capaCajas);

        foreach (Collider col in objetosGolpeados)
        {
            Box caja = col.GetComponent<Box>();
            if (caja != null)
            {
                caja.RecibirAtaque();
            }
        }
    }

    // Se ejecuta automáticamente cuando el CharacterController toca cualquier collider
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Si el jugador está cayendo o tocando la parte superior de la caja (normal apunta hacia arriba)
        if (hit.normal.y > 0.6f)
        {
            Box caja = hit.collider.GetComponent<Box>();
            if (caja != null)
            {
                caja.VerificarSaltoEncima(this.gameObject);
            }
        }
    }

    // Dibuja una esfera roja en el editor para que puedas ajustar el alcance del ataque visualmente
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 puntoGolpe = transform.TransformPoint(desplazamientoAtaque);
        Gizmos.DrawWireSphere(puntoGolpe, radioAtaque);
    }
}
