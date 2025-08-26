using UnityEngine;
using UnityEngine.AI;

namespace Estructuras
{
    public class Huerto : Estructura
    {
        private System.Action generarCallback;
         public NavMeshRebuilder navMesh;
        private void Awake()
        {
            navMesh = FindFirstObjectByType<NavMeshRebuilder>();
            inventario = FindAnyObjectByType<Inventario>();
        }
        void Start()
        {
            GestorEstructuras.Instancia.todasLosHuertos.Add(this);
            enConstruccion = true;

            vida = 0f;
            ataca = false;
            trabajadoresMaximos = 2;
            trabajadores = 0;
            nivel = 1;
            diasParaConstruir = 3;
            diasConstruccionRestantes = diasParaConstruir;
            navMesh.surface.BuildNavMesh();
            TiempoJuego.eventoDiario += ProcesoConstruccion; 
            generarCallback = () => Generate(Recursos.Comida,4);
            TiempoJuego.eventoCadaDosDias += generarCallback;
        }
        
        void OnDisable()
        {
            // Desuscripción para evitar errores si se destruye el objeto
            TiempoJuego.eventoCadaDosDias -= generarCallback;
            TiempoJuego.eventoDiario -= ProcesoConstruccion;
        }
        
        
    }
}
