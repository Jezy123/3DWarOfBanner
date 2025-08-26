using UnityEngine;

namespace Estructuras
{
    public class Mina : Estructura
    {
        public GameObject piedraReemplazada;

        private Recursos recursoGenerado;
        private bool registrado;
        public NavMeshRebuilder navMesh;
        private void Awake()
        {
            navMesh = FindFirstObjectByType<NavMeshRebuilder>();
            inventario = FindAnyObjectByType<Inventario>();
        }
        void Start()
        {
            GestorEstructuras.Instancia.todasLasMinas.Add(this);

            enConstruccion = true;
            tiempoConstruccion = 3;
            diasConstruccionRestantes = diasParaConstruir;
            navMesh.surface.BuildNavMesh();
            vida = 50f;
            ataca = false;
            trabajadoresMaximos = 4;
            trabajadores = 0;
            registrado = false;
            nivel = 1;
            TiempoJuego.eventoDiario += ProcesoConstruccion;
        }

        void Update()
        {
            if (!registrado && piedraReemplazada != null)
            {
                // Asignar el recurso según el tag
                string modeloAActivar = "";

                switch (piedraReemplazada.tag)
                {
                    case "Piedra":
                        recursoGenerado = Recursos.Piedra;
                        modeloAActivar = "MinaPiedra";
                        break;
                    case "Carbon":
                        recursoGenerado = Recursos.Carbon;
                        modeloAActivar = "MinaCarbon";
                        break;
                    case "Hierro":
                        recursoGenerado = Recursos.MenaHierro;
                        modeloAActivar = "MinaHierro";
                        break;
                    default:
                        Debug.LogWarning("Tag de piedraReemplazada no reconocido: " + piedraReemplazada.tag);
                        break;
                }

                // Buscar el hijo llamado "Mina"
                Transform minaTransform = transform.Find("Minas");
                if (minaTransform != null)
                {
                    // Desactivar todos los hijos de "Mina"
                    foreach (Transform child in minaTransform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    // Activar solo el modelo correspondiente
                    Transform modelo = minaTransform.Find(modeloAActivar);
                    if (modelo != null)
                    {
                        modelo.gameObject.SetActive(true);
                    }
                    else
                    {
                        Debug.LogWarning("No se encontró el modelo: " + modeloAActivar + " dentro de Mina");
                    }
                }
                else
                {
                    Debug.LogWarning("No se encontró el objeto hijo 'Mina'");
                }

                // Suscribirse al evento
                TiempoJuego.eventoCadaDosDias += GenerarRecurso;
                registrado = true;
            }
        }


         private void GenerarRecurso()
        {
            Debug.Log("Generando recurso para " + gameObject.name + ": " + recursoGenerado);
            
                switch (piedraReemplazada.tag)
                {
                    case "Piedra":
                        Generate(recursoGenerado, 7);
                        break;
                    case "Carbon":
                        Generate(recursoGenerado, 4);
                        break;
                    case "Hierro":
                        Generate(recursoGenerado, 5);
                        break;
                    default:
                        Debug.LogWarning("No genera recursos la mina " + piedraReemplazada.tag);
                        break;
                }

            
        }
    }
}