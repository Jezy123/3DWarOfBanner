using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Estructuras;
using UnityEngine.AI;
using Unity.VisualScripting;

public class Aldeano : MonoBehaviour
{
    public int id;
    public string nombre;
    public Estructura puestoDeTrabajo;
    public Vector3 destino;
    public float velocidad = 2f;
    private NavMeshAgent agent;
    private bool buscandoTrabajo = false;
    public Inventario inventario;
    public Animator animator;
 

    private void Start()
    {
        StartCoroutine(IntentarBuscarTrabajo());
        agent = GetComponent<NavMeshAgent>();
        inventario = FindAnyObjectByType<Inventario>();
        TiempoJuego.eventoDiario += Comer;
        animator = GetComponentInChildren<Animator>();

    }
    private void Comer()
    {
        inventario.RemoveRecursos(Recursos.Comida, 1);
    }
    private void Update()
    {
        if (puestoDeTrabajo != null){
   
            Vector2 tilePos = puestoDeTrabajo.tilesOcupados[0].Posicion;
            float altura = 0.5f; // o lo que sea tu altura de caminos
            Vector3 destino = new Vector3(tilePos.x, altura, tilePos.y);
            agent.SetDestination(destino);
        }
        if (animator != null)
        {
            float velocidad = agent.velocity.magnitude;
            animator.SetFloat("velocidad", velocidad);
        }
    }

    private void BuscarTrabajo()
    {
        Estructura trabajo = GestorEstructuras.Instancia.BuscarTrabajoDisponible();

        if (trabajo != null)
        {
            puestoDeTrabajo = trabajo;
            puestoDeTrabajo.trabajadores++;
        }
        else
        {
            puestoDeTrabajo = null;
        }
    }
    
    private IEnumerator IntentarBuscarTrabajo()
    {
        buscandoTrabajo = true;

        while (puestoDeTrabajo == null)
        {
            BuscarTrabajo(); // intenta una vez

            if (puestoDeTrabajo == null)
            {
                // espera 2 segundos antes de intentar otra vez
                yield return new WaitForSeconds(2f);
            }
        }

        buscandoTrabajo = false;
    }
}
