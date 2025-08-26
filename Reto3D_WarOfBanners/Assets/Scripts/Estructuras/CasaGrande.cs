using System.Collections;
using UnityEngine;

namespace Estructuras 
{
    public class CasaGrande : Estructura
    {

        void Awake()
        {
            tamano = new Vector2Int(2, 2);
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GestorEstructuras.Instancia.todasLasCasasGrandes.Add(this);
            tamano = new Vector2Int(1, 1);
            enConstruccion = true;
            tiempoConstruccion = 0;
            diasParaConstruir = 5;
            diasConstruccionRestantes = diasParaConstruir;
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

            inventario.AddMaxRecursos(Recursos.Aldeanos, 20);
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
            GestorEstructuras.Instancia.todasLasCasasGrandes.Remove(this);
            GestorEstructuras.Instancia.ActualizarListaGeneral();
            inventario.RemoveMaxRecursos(Recursos.Aldeanos, 20);

        }
    }  
}
