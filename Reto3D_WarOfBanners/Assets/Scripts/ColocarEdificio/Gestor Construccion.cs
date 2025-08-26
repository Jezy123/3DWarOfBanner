using UnityEngine;
using System.Collections.Generic;

public class GestorConstruccion : MonoBehaviour
{
    public Inventario inventario; // Asigna en el Inspector o busca por código

    public bool IntentarConstruir(CosteConstruccionSO coste, GameObject prefabEstructura, Vector3 posicion)
    {
        Dictionary<Recursos, int> recursosNecesarios = new();

        foreach (var recurso in coste.recursos)
        {
            recursosNecesarios[recurso.tipo] = recurso.cantidad;
        }

        // Verificar si el jugador tiene los recursos
        bool tieneRecursos = inventario.RemoveRecursosLote(recursosNecesarios);
        if (!tieneRecursos)
        {
            Debug.Log("No tienes los recursos suficientes para construir.");
            return false;
        }
        else {
           // GameObject nuevaEstructura = Instantiate(prefabEstructura, posicion, Quaternion.identity);
            //Estructura estructuraScript = nuevaEstructura.GetComponent<Estructura>();
        }
      
        return true;
    }
}