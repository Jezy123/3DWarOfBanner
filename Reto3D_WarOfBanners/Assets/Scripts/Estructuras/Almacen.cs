using System.Collections;
using UnityEngine;

namespace Estructuras
{
    public class Almacen : Estructura
    {
        void Start()
        {
            GestorEstructuras.Instancia.todosLosAlmacenes.Add(this);
            enConstruccion = true;
            tiempoConstruccion = 0;
            vida = 100f;
            ataca = false;
            trabajadoresMaximos= 1;
            nivel = 1;
            diasConstruccionRestantes = 4;
            diasConstruccionRestantes = diasParaConstruir;
            TiempoJuego.eventoDiario += ProcesoConstruccion;
            inventario = FindFirstObjectByType<Inventario>();
            StartCoroutine(EsperarFinConstruccion());
            
        }
        private IEnumerator EsperarFinConstruccion()
        {
            while (diasConstruccionRestantes > 0)
            {
                yield return new WaitForSeconds(1f); // o el tiempo que consideres
            }

            inventario.AddMaxRecursos(Recursos.Madera, 1000);
            inventario.AddMaxRecursos(Recursos.Piedra, 1000);
            inventario.AddMaxRecursos(Recursos.Hierro, 1000);
            inventario.AddMaxRecursos(Recursos.Carbon, 250);
            inventario.AddMaxRecursos(Recursos.Comida, 250);
        }
        void OnDestroy()
        {
            GestorEstructuras.Instancia.todosLosAlmacenes.Remove(this);
            GestorEstructuras.Instancia.ActualizarListaGeneral();
            if (!enConstruccion)
            {
                inventario.RemoveMaxRecursos(Recursos.Madera, 1000);
                inventario.RemoveMaxRecursos(Recursos.Piedra, 1000);
                inventario.RemoveMaxRecursos(Recursos.Hierro, 1000);
                inventario.RemoveMaxRecursos(Recursos.Carbon, 250);
                inventario.RemoveMaxRecursos(Recursos.Comida, 250);
            }
          
        
        }
    }
}
