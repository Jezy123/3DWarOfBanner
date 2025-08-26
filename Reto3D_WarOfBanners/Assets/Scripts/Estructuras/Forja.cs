using UnityEngine;
using System.Collections.Generic;

namespace Estructuras
{
    public class Forja : Estructura
    {
        public NavMeshRebuilder navMesh;
        void Awake()
        {
            tamano = new Vector2Int(1, 1);
            inventario = FindFirstObjectByType<Inventario>();
            navMesh = FindFirstObjectByType<NavMeshRebuilder>();
    }

        void Start()
        {
           
            enConstruccion = true;
            tiempoConstruccion = 0;
            diasConstruccionRestantes = diasParaConstruir;
            vida = 50f;
            ataca = false;
            trabajadoresMaximos = 4;
            trabajadores = 0;
            nivel = 1;

            TiempoJuego.eventoDiario += ProcesoConstruccion;
            TiempoJuego.eventoCadaDosDias += GenerarHierro;
            navMesh.surface.BuildNavMesh();
        }

        void OnDisable()
        {
            TiempoJuego.eventoCadaDosDias -= GenerarHierro;
            TiempoJuego.eventoDiario -= ProcesoConstruccion;
        }

        void GenerarHierro()
        {
            // Aquí se llama al Generate especial para la forja
            Generate(Recursos.Hierro, 1);
        }


        // Sobrescribimos Generate con lógica especial
        public override void Generate(Recursos recurso, int cantidad)
        {
            if (enConstruccion || trabajadores <= 0 || !EstaCercaDeCamino())
                return;

            Dictionary<Recursos, int> necesarios = new()
            {
                { Recursos.Carbon, 1 * trabajadores },
                { Recursos.MenaHierro, 1 * trabajadores }
            };

            if (inventario.RemoveRecursosLote(necesarios))
            {
                inventario.AddRecursos(Recursos.Hierro, cantidad * trabajadores);
                Debug.Log($"[FORJA] Se generaron {cantidad * trabajadores} Hierro(s)");
            }
            else
            {
                Debug.LogWarning("[FORJA] No hay suficientes recursos para fundir hierro");
            }
        }
    }
}
