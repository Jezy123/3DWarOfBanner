using Estructuras;
using UnityEngine;
using System.Collections.Generic;

public class GestorCaminos : MonoBehaviour
{
    public static GestorCaminos Instancia;

    void Awake()
    {
        Instancia = this;
    }

    private bool CaminoConectadoAAlmacen(Estructura caminoInicial)
    {
        var almacenes = GestorEstructuras.Instancia.todosLosAlmacenes;
        var ayuntamientos = GestorEstructuras.Instancia.todosLosAyuntamientos;

        // ✅ 1. Chequeo de conexión directa usando SonVecinos
        foreach (var estructura in almacenes)
        {
            if (SonVecinos(caminoInicial, estructura))
                return true;
        }

        foreach (var ayuntamiento in ayuntamientos)
        {
            if (SonVecinos(caminoInicial, ayuntamiento))
                return true;
        }

        // ✅ 2. BFS para detectar caminos conectados indirectamente
        var caminos = GestorEstructuras.Instancia.todasLosCaminos;
        var visitados = new HashSet<Estructura>();
        var cola = new Queue<Estructura>();

        cola.Enqueue(caminoInicial);
        visitados.Add(caminoInicial);

        while (cola.Count > 0)
        {
            var actual = cola.Dequeue();

            // Revisa si el camino actual está al lado de almacén o ayuntamiento
            foreach (var estructura in almacenes)
            {
                if (!visitados.Contains(estructura) && SonVecinos(actual, estructura))
                    return true;
            }

            foreach (var ayuntamiento in ayuntamientos)
            {
                if (!visitados.Contains(ayuntamiento) && SonVecinos(actual, ayuntamiento))
                    return true;
            }

            // Recorre caminos vecinos
            foreach (Estructura vecino in caminos)
            {
                if (!visitados.Contains(vecino) && SonVecinos(actual, vecino))
                {
                    cola.Enqueue(vecino);
                    visitados.Add(vecino);
                }
            }
        }

        return false;
    }

    public void ValidarConexionesDeTodosLosCaminos()
    {
        foreach (var camino in GestorEstructuras.Instancia.todasLosCaminos)
        {
            bool conectado = CaminoConectadoAAlmacen(camino);
            camino.conectado = conectado;
        }
    }

    private bool SonVecinos(Estructura a, Estructura b)
    {
        foreach (var tileA in a.tilesOcupados)
        {
            foreach (var tileB in b.tilesOcupados)
            {
                int dx = Mathf.Abs(tileA.Posicion.x - tileB.Posicion.x);
                int dy = Mathf.Abs(tileA.Posicion.y - tileB.Posicion.y);

                if (dx + dy == 1) // Solo ortogonales (no diagonales)
                {
                    return true;
                }
            }
        }
        return false;
    }
}

