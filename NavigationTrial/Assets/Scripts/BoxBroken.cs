using UnityEngine;

public class BoxBroken : MonoBehaviour
{
    [Header("Configuración de Explosión")]
    public float fuerzaExplosion = 150f;
    public float radioExplosion = 2f;
    public float tiempoVidaTrozos = 2.5f;

    private void Start()
    {
        // Recorre todos los trozos hijos del prefab BoxBroken 1
        foreach (Transform trozo in transform)
        {
            // Añade colisión convexa para que choquen con el suelo sin errores
            MeshCollider col = trozo.gameObject.AddComponent<MeshCollider>();
            col.convex = true;

            // Añade físicas para que caigan por gravedad
            Rigidbody rb = trozo.gameObject.AddComponent<Rigidbody>();
            rb.mass = 0.2f;

            // Empuja los trozos ligeramente hacia afuera
            rb.AddExplosionForce(fuerzaExplosion, transform.position, radioExplosion);
        }

        // Destruye todo el grupo de trozos pasados unos segundos
        Destroy(gameObject, tiempoVidaTrozos);
    }
}