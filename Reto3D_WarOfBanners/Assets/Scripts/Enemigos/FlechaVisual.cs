using UnityEngine;

public class FlechaVisual : MonoBehaviour
{
    private Transform objetivo;
    public float velocidad = 10f;
    public float distanciaDestruccion = 0.2f; // Puedes ajustar este valor en el Inspector

    Vector3 direccion;

    public void Inicializar(Transform objetivo)
    {
        this.objetivo = objetivo;
        direccion = (objetivo.position - transform.position).normalized;
        Destroy(gameObject, 0.5f); // Desaparece tras un tiempo máximo
    }

    void Update()
    {
        if (objetivo == null)
        {
            Destroy(gameObject);
            return;
        }
        direccion = (objetivo.position - transform.position).normalized;
        // Verificar si está lo suficientemente cerca
        if (Vector3.Distance(transform.position, objetivo.position) < distanciaDestruccion)
        {
            Destroy(gameObject);
            return;
        }

        // Mover hacia el objetivo
        transform.position += direccion * velocidad * Time.deltaTime;

        // Opcional: rotar para que mire en esa dirección
        transform.forward = direccion;
    }
}
