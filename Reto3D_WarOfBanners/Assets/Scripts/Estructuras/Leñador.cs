using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Estructuras
{
    public class Lenador : Estructura
    {
        private System.Action generarCallback;
        GenerarMundo GenerarMundo;
        public GameObject prefabArbol;
        public NavMeshRebuilder navMesh;
        private void Awake()
        {
            navMesh = FindFirstObjectByType<NavMeshRebuilder>();
            inventario = FindFirstObjectByType<Inventario>();
        }

        void Start()
        {
            GestorEstructuras.Instancia.todosLosLenadores.Add(this);
            enConstruccion = true;
            GenerarMundo = FindAnyObjectByType<GenerarMundo>();
            vida = 50f;
            ataca = false;
            trabajadoresMaximos = 4;
            trabajadores = 0;
            nivel = 1;
            diasParaConstruir = 3;
            diasConstruccionRestantes = diasParaConstruir;
            navMesh.surface.BuildNavMesh();
            TiempoJuego.eventoDiario += ProcesoConstruccion;

            // ✅ Lambda con parámetro específico
            generarCallback = () => Generate(Recursos.Madera,3);
            TiempoJuego.eventoCadaDosDias += generarCallback;

            StartCoroutine(GenerarCadaSegundos());

        }

        IEnumerator GenerarCadaSegundos()
        {
            while (true)
            {
                yield return new WaitForSeconds(60f);

                if (!enConstruccion) // Opcional: no generar si no está construido
                    GenerarVisualRecursoAlrededor();
            }
        }


        void OnDisable()
        {
            // Desuscripción para evitar errores si se destruye el objeto
            TiempoJuego.eventoCadaDosDias -= generarCallback;
            TiempoJuego.eventoDiario -= ProcesoConstruccion;
        }
        Vector2Int DireccionAleatoria()
        {
            Vector2Int offset;

            do
            {
                int offsetX = Random.Range(-3, 4); // -3 a 3 inclusive
                int offsetY = Random.Range(-3, 4);
                offset = new Vector2Int(offsetX, offsetY);
            } while (offset == Vector2Int.zero); // evita el centro (opcional)

            return offset;
        }


        public void GenerarVisualRecursoAlrededor()
        {
            for (int i = 0; i < 2; i++)
            {
                Vector2Int offset = DireccionAleatoria();
                Vector2Int posicionVecina = tilesOcupados[0].Posicion + offset;

                Tile tileVecina = GenerarMundo.BuscarTileEnPosicion(posicionVecina.x, posicionVecina.y);
                if (tileVecina != null && tileVecina.Contenido == null)
                {
                    Vector3 posicionMundo = tileVecina.transform.position + Vector3.up * 0.7f;
                    GameObject arbol = Instantiate(prefabArbol, posicionMundo, Quaternion.identity);
                    tileVecina.Contenido = arbol.GetComponent<Estructura>();
                    arbol.transform.localScale = Vector3.zero; // inicia invisible
                    StartCoroutine(AnimarCrecimiento(arbol, 3f)); // 2 segundos de "crecimiento"
                }
            }
        }

        IEnumerator AnimarCrecimiento(GameObject arbol, float duracion)
        {
            Vector3 escalaInicial = Vector3.zero;
            Vector3 escalaFinal = new Vector3 (0.714f, 0.714f, 0.714f); // Cambia si usas otra escala base

            float tiempo = 0;
            while (tiempo < duracion)
            {
                float t = tiempo / duracion;
                arbol.transform.localScale = Vector3.Lerp(escalaInicial, escalaFinal, t);
                tiempo += Time.deltaTime;
                yield return null;
            }

            arbol.transform.localScale = escalaFinal; // Asegura tamaño final
        }
        
        void OnDestroy()
        {
            GestorEstructuras.Instancia.todosLosLenadores.Remove(this);
            GestorEstructuras.Instancia.ActualizarListaGeneral();


        }

    }



}
