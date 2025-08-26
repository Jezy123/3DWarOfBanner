using System;
using System.Collections.Generic;
using Estructuras;
using UnityEngine;
public class Enemigo : MonoBehaviour
{
    public Transform objetivoActual;
    public float velocidad = 2f;
    public float vida = 100f;
    public float rangoAtaque = 2.5f;
    public float dano = 10f;
    public AtaqueEnemigos enemigos;
    protected virtual void Start()
    {
        enemigos = FindObjectOfType<AtaqueEnemigos>();
        BuscarObjetivoMasCercano();
    }

    protected virtual Transform BuscarObjetivoMasCercano()
    {
        GestorEstructuras.Instancia.ActualizarListaGeneral();
        List<Estructura> estructuras = GestorEstructuras.Instancia.todasLasEstructuras;
        float distanciaMinima = 9000f;
        Transform mejorObjetivo = null;

        foreach (var estructura in estructuras)
        {
            // Solo consideramos estructuras válidas
            if (!(estructura is Almacen || estructura is Ayuntamiento || estructura is Casa))
                continue;

            float distancia = Vector3.Distance(transform.position, estructura.transform.position);
            if (distancia < distanciaMinima)
            {
                distanciaMinima = distancia;
                mejorObjetivo = estructura.transform;
            }
        }

        objetivoActual = mejorObjetivo;
        return mejorObjetivo;
    }

    protected virtual void Update()
    {
        if (objetivoActual == null)
        {
            objetivoActual = BuscarObjetivoMasCercano();
            if (objetivoActual == null)
                return; // No hay objetivo válido, no hacer nada
        }

        float distancia = Vector3.Distance(transform.position, objetivoActual.position);

        if (distancia > rangoAtaque)
        {
            MoverHaciaObjetivo();
        }
        else
        {
            Atacar();
        }
    }


    protected virtual void MoverHaciaObjetivo()
    {
        transform.position = Vector3.MoveTowards(transform.position, objetivoActual.position, velocidad * Time.deltaTime);
    }

    protected virtual void Atacar()
    {
        Estructura estructura = objetivoActual.GetComponent<Estructura>();

        if (estructura != null)
        {
            estructura.vida -= dano * Time.deltaTime;
            if(estructura.vida < 0)
            {
                estructura.Destruir();
            }
        }

        if (estructura == null || estructura.vida <= 0)
        {
            objetivoActual = null;
            BuscarObjetivoMasCercano();
        }
    }

    public virtual void RecibirDaño(float cantidad)
    {
        vida -= cantidad;
        if (vida <= 0)
        {

            Morir();
        }
    }

    protected virtual void Morir()
    {
        enemigos.enemigosVivos--;
        Destroy(gameObject);
    }

   
}

