using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;
namespace Estructuras
{
    public class Ayuntamiento : Estructura
    {
        public NavMeshRebuilder navMesh;
        

        private bool destruido = false;

        void Awake()
        {
            navMesh = FindFirstObjectByType<NavMeshRebuilder>();
            tamano = new Vector2Int(3, 3);
        }

        void Start()
        {
            GestorEstructuras.Instancia.todosLosAyuntamientos.Add(this);
            tamano = new Vector2Int(3, 3);
            enConstruccion = true;
            tiempoConstruccion = 0;
            vida = 100f;
            ataca = true;
            trabajadores = 0;
            nivel = 1;
            navMesh.surface.BuildNavMesh();
            inventario = FindFirstObjectByType<Inventario>();
            inventario.AddMaxRecursos(Recursos.Madera, 1000);
            inventario.AddMaxRecursos(Recursos.Piedra, 1000);
            inventario.AddMaxRecursos(Recursos.Hierro, 1000);
            inventario.AddMaxRecursos(Recursos.Carbon, 250);
            inventario.AddMaxRecursos(Recursos.MenaHierro, 250);
            inventario.AddMaxRecursos(Recursos.Comida, 250);
            inventario.AddMaxRecursos(Recursos.Aldeanos, 10);
            inventario.AddRecursos(Recursos.Comida, 50);
            inventario.AddRecursos(Recursos.Madera, 300);
            inventario.AddRecursos(Recursos.Carbon, 50);
            inventario.GenerateAldeanos();
            inventario.GenerateAldeanos();
        }

        void Update()
        {
            if (!destruido && vida <= 0)
            {
                destruido = true;
                ayuntirado();
                Debug.Log("Ha entrado al update");
            }
        }
        void onDestroy()
        {
            ayuntirado();

        }

        void ayuntirado()

        {
            GameObject canvasGO = null;

            foreach (Canvas c in Resources.FindObjectsOfTypeAll<Canvas>())
            {
                if (c.name == "GameOver")
                {
                    canvasGO = c.gameObject;
                    break;
                }
            }

            if (canvasGO != null)
            {
                canvasGO.SetActive(true);
            }
            else
            {
                Debug.LogWarning("Canvas GameOver no encontrado");
            }

            Time.timeScale = 0f;
            Debug.Log("Ayuntamiento destruido. Juego detenido.");
         }

        public override void Destruir()
        {
            Debug.Log("No se puede destruir el ayuntamiento");
        }
    }  

}
    