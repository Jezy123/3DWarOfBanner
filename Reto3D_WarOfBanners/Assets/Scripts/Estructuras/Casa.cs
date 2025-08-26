using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Estructuras 
{
    public class Casa : Estructura
    {
     
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GestorEstructuras.Instancia.todasLasCasas.Add(this);
            tamano = new Vector2Int(1, 1);
            enConstruccion = true;
            diasParaConstruir = 3;
            diasConstruccionRestantes = diasParaConstruir;
            tiempoConstruccion = 0;
            vida = 100f;
            ataca = false;
            trabajadores = 0;
            nivel = 1;
            inventario = FindFirstObjectByType<Inventario>();
            TiempoJuego.eventoDiario += ProcesoConstruccion;
            StartCoroutine(EsperarFinConstruccion());

        }
        private IEnumerator EsperarFinConstruccion()
        {
            while (diasConstruccionRestantes > 0)
            {
                yield return new WaitForSeconds(1f); // o el tiempo que consideres
            }

            inventario.AddMaxRecursos(Recursos.Aldeanos, 4);
        }



        // Update is called once per frame
        void Update()
        {
            
        }
        public override void Destruir()
        {
            // Aqu� va toda tu l�gica previa a destruir
            Debug.Log("Estructura destruida: " + gameObject.name);

            Destroy(gameObject);
        }
        void OnDestroy()
        {
            Debug.Log("OnDestroy ejecutado");
        
           
            GestorEstructuras.Instancia.todasLasCasas.Remove(this);
            GestorEstructuras.Instancia.ActualizarListaGeneral();
            inventario.RemoveMaxRecursos(Recursos.Aldeanos, 4);
        }

    }  
}
