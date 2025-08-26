using System;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class Goblin : Enemigo
{
    private NavMeshAgent agent;
    private Vector3 ultimoDestino;
    protected override void Start()
    {
        base.Start();
        enemigos = FindObjectOfType<AtaqueEnemigos>();
        velocidad = 2f;
        vida = 80f;
        dano = 12f;
        rangoAtaque = 1f;
        agent = GetComponent<NavMeshAgent>();
       
        if (agent != null)
        {
            agent.speed = velocidad;
        }
        else
        {
            Debug.LogError("No se encontró NavMeshAgent en " + gameObject.name);
        }
        

    }

    private void OnEnable()
    {        
        agent = GetComponent<NavMeshAgent>();
    }

    protected override void MoverHaciaObjetivo()
    {
        if (agent != null && agent.isOnNavMesh && objetivoActual != null)
        {
            if (agent.velocity.magnitude < 0.01f)
            {
                AtacarEnTodo(); // Ataca la estructura para despejarla
               
            }

            if (Vector3.Distance(ultimoDestino, objetivoActual.position) > 0.5f)
            {
                Debug.Log(objetivoActual.position);
                Vector3 objetivo = new Vector3(objetivoActual.position.x, 0.8f, objetivoActual.position.z);
                agent.SetDestination(objetivo);
                ultimoDestino = objetivo;
            }
            
        }
        else
        {
            BuscarObjetivoMasCercano();
        }

    }
    private void AtacarEnTodo()
    {
        Vector3 origen = transform.position + Vector3.up * 0.5f;
        Vector3[] direcciones = { transform.forward, -transform.forward, transform.right, -transform.right };
        float distanciaAtaque = 0.5f;

        foreach (Vector3 dir in direcciones)
        {
            Ray ray = new Ray(origen, dir);
            if (Physics.Raycast(ray, out RaycastHit hit, distanciaAtaque))
            {
                Estructura estructura = hit.collider.GetComponent<Estructura>();
                if (estructura != null)
                {
                    estructura.vida -= dano * Time.deltaTime;

                    if (estructura.vida <= 0)
                    {
                        estructura.Destruir();
                        objetivoActual = null;
                        BuscarObjetivoMasCercano();
                    }
                }
            }
        }
    }


}
