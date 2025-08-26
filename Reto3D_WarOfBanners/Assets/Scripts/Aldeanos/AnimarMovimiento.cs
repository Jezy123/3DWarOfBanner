using UnityEngine;

public class AnimarMovimiento : MonoBehaviour

{
    public Animator animator;
    private Vector3 ultimaPosicion;
    public float umbralMovimiento = 0.01f; // Sensibilidad

    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        ultimaPosicion = transform.position;
    }

    void Update()
    {
        float distancia = Vector3.Distance(transform.position, ultimaPosicion);

        bool seMueve = distancia > umbralMovimiento;

        animator.SetBool("Caminando", seMueve);

        ultimaPosicion = transform.position;
    }
}
