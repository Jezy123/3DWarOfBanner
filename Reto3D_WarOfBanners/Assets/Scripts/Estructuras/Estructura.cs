using Estructuras;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Estructura : MonoBehaviour
{
    public Vector2Int tamano = new Vector2Int(1, 1);
    public bool enConstruccion;
    public int tiempoConstruccion;
    public CosteConstruccionSO costeConstruccion;

    public float vida;

    public bool ataca;
    public int daño;

    public int diasConstruccionRestantes;
    public int diasParaConstruir = 3;

    public int trabajadoresMaximos;
    public int trabajadores;
    public int nivel;

    public List<Tile> tilesOcupados = new List<Tile>();
    public Inventario inventario;
    void OnEnable() {
        // Suscripción al evento
    }
 
    void OnDisable() {
        // De momento nada
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    void Awake()
    {
        inventario = FindFirstObjectByType<Inventario>();
    }

    // Update is called once per frame
    void Update()
    {
            
    }
       
    public void ProcesoConstruccion() {
        diasConstruccionRestantes--;
        Debug.Log("Días restantes para construcción: " + diasConstruccionRestantes);
        
        if (diasConstruccionRestantes <= 0)
        {
            enConstruccion = false;
            TiempoJuego.eventoDiario -= ProcesoConstruccion; //  Desuscripción para evitar lag  
            Debug.Log("¡Edificio terminado!");
            
            foreach (Transform child in transform)
            {
                if (child.name == "Andamio")
                {
                    child.gameObject.SetActive(false);
                }
                else
                {
                    child.gameObject.SetActive(true);
                }
            }
        }
        
    }
        
    public bool EstaCercaDeCamino()
    {
        if (tilesOcupados == null || tilesOcupados.Count == 0)
        {
            Debug.LogWarning("tilesOcupados está vacío. No se puede verificar cercanía al camino.");
            return false;
        }

        Vector2Int[] direcciones = new Vector2Int[]
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };

        foreach (Vector2Int dir in direcciones)
        {
            Vector2Int vecino = tilesOcupados[0].Posicion + dir;
            Debug.Log("Verificando vecino: " + vecino);

            foreach (Camino estructura in GestorEstructuras.Instancia.todasLosCaminos)
            {
                if (estructura.tilesOcupados != null && estructura.tilesOcupados.Count > 0)
                {
                    Vector2Int posCamino = estructura.tilesOcupados[0].Posicion;
                    Debug.Log($"Comparando con camino en {posCamino}, conectado: {estructura.conectado}");

                    if (posCamino == vecino && estructura.conectado)
                    {
                        Debug.Log("Camino encontrado y conectado cerca.");
                        return true;
                    }
                }
            }
        }

        return false;
    }

    public virtual void Generate(Recursos recurso, int cantidad)
    {
        
       
        if (!enConstruccion)
        {
            Debug.Log(EstaCercaDeCamino());
            if (EstaCercaDeCamino())
            {


                if (trabajadores > 0)
                {
                   
                    inventario.AddRecursos(recurso, cantidad * trabajadores);

                }
                else
                {
                    Debug.Log("No hay trabajadores suficientes");
                }
            }
        }
    }

    public virtual void Destruir()
    {
        Destroy(gameObject);
    }

}