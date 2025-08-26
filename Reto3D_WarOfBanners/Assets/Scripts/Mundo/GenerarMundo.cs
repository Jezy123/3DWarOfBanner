using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Estructuras;
using System.IO;                   // Para File, Path

public class GenerarMundo : MonoBehaviour
{
    public int Tamano = VariablesGlobales.tamanoMapa;

    public GameObject prefabTile; // Tierra
    public GameObject aquaTile;   // Agua
    public GameObject arenaTile;  // Arena/costa
    public Transform contenedorMapa; // arrastra aquí tu GameObject "Mapa" en el inspector
    public Canvas cargando;
    public float escala = 8f;
    public float escalaObjetos = 20f;

    private int[,] mapaTiles;
    private int[,] objetoTiles;
    //Diccionario listas/arrays de javascript para mapear
    private Dictionary<Vector2Int, Tile> tilesPorPosicion = new Dictionary<Vector2Int, Tile>();
    [SerializeField] public GameObject arbolPrefab;
    [SerializeField] public GameObject piedraPrefab;
    [SerializeField] public GameObject carbonPrefab;
    [SerializeField] public GameObject hierroPrefab;
    [SerializeField] public GameObject arbustoPrefab;

    void Start()
    {
        Tamano = VariablesGlobales.tamanoMapa;
        int ancho = Tamano;
        int alto = Tamano;
        mapaTiles = new int[ancho, alto];

        GenerarArray(ancho, alto);
        //InstanciarMapaCoroutine(ancho, alto);
        GenerarObjetosArray(ancho, alto);
        //InstanciarObjetos(ancho, alto);
        //GuardarProyecto("MundoGuachis");
        //CargarProyecto("MundoGuachis");
        StartCoroutine(GenerarTodo(ancho,alto));
       



    }
    IEnumerator GenerarTodo(int ancho, int alto)
    {
        // Esperar a que el mapa se instancie completamente
        yield return StartCoroutine(InstanciarMapaCoroutine(ancho, alto));

        // Ahora que el mapa está listo, instancia los objetos
        yield return StartCoroutine(InstanciarObjetosCoroutine(ancho, alto));

        AtaqueEnemigos atqDificultad = FindFirstObjectByType<AtaqueEnemigos>();
        atqDificultad.IniciarNavMesh();
        CargarCanvas();
 
        ColocarEdificio colocar = FindFirstObjectByType<ColocarEdificio>();
        colocar.SeleccionarAyuntamiento();
        // Aquí podrías seguir con otros pasos dependientes
    }
    void CargarCanvas()
    {
        cargando.enabled = false;
    }

    IEnumerator InstanciarObjetosCoroutine(int ancho, int alto)
    {
        GameObject contenedorObjetos = new GameObject("Objetos");

        float offsetX = Random.Range(0f, 9999f);
        float offsetY = Random.Range(0f, 9999f);

        int contador = 0;
        int objetosPorFrame = 10;

        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                Tile tile = BuscarTileEnPosicion(x, y);
                if (tile == null) continue;

                int tipoObjeto = objetoTiles[x, y];
                Vector3 posicion = new Vector3(x, 0.7f, y);

                if ((tile.TipoDeTile == TileType.Tierra || tile.TipoDeTile == TileType.Arena) && tipoObjeto > 0)
                {
                    GameObject prefab = null;

                    switch (tipoObjeto)
                    {
                        case 1: prefab = arbolPrefab; break;
                        case 2: prefab = piedraPrefab; posicion.y = 0.44f; break;
                        case 3: prefab = carbonPrefab; posicion.y = 0.44f; break;
                        case 4: prefab = hierroPrefab; posicion.y = 0.44f; break;
                    }

                    if (prefab != null)
                    {
                        GameObject objetoGO = Instantiate(prefab, posicion, Quaternion.Euler(0, Random.Range(0, 360), 0), contenedorObjetos.transform);
                        Estructura estructura = objetoGO.GetComponent<Estructura>();
                        if (estructura != null)
                        {
                            tile.Contenido = estructura;
                            estructura.tilesOcupados.Add(tile);
                        }

                        contador++;
                        if (contador >= objetosPorFrame)
                        {
                            contador = 0;
                            yield return null; // Pausa un frame cada X objetos
                        }
                    }
                }
            }
        }

        // Final opcional
        yield break;
    }

    public Tile BuscarTileEnPosicion(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);
        return tilesPorPosicion.ContainsKey(pos) ? tilesPorPosicion[pos] : null;
    }

    void GenerarObjetosArray(int ancho, int alto)
    {
        objetoTiles = new int[ancho, alto];

        float offsetX = Random.Range(0f, 9999f);
        float offsetY = Random.Range(0f, 9999f);

        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                // Solo colocar objetos sobre tierra
                if (mapaTiles[x, y] == 2)
                {
                    float xCoord = (float)x / ancho * escalaObjetos + offsetX;
                    float yCoord = (float)y / alto * escalaObjetos + offsetY;
                    float ruido = Mathf.PerlinNoise(xCoord, yCoord);

                    if (ruido > 0.7f)
                    {
                        objetoTiles[x, y] = 1; // Árbol
                    }
                    else if (Random.Range(0, 450) < 1) // ~3% de probabilidad de colocar una piedra
                    {
                        objetoTiles[x, y] = 2; // Piedra
                    }
                    else if (Random.Range(0, 500) < 1) 
                    {
                        objetoTiles[x, y] = 3; // Piedra
                    }
                    else if (Random.Range(0, 500) < 1) 
                    {
                        objetoTiles[x, y] = 4; 
                    }
                  

                }
            }
        }
    }


    void GenerarArray(int ancho, int alto)
    {
        float offsetX = Random.Range(0f, 9999f);
        float offsetY = Random.Range(0f, 9999f);

        float escalaRuido = escala;
        Vector2 centro = new Vector2(ancho / 2f, alto / 2f);
        float radioMaximo = Mathf.Min(ancho, alto) / 2f;

        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                // Normalizar coordenadas del ruido
                float xCoord = (float)x / ancho * escalaRuido + offsetX;
                float yCoord = (float)y / alto * escalaRuido + offsetY;
                float ruido = Mathf.PerlinNoise(xCoord, yCoord);

                // Calcular distancia normalizada al centro
                float distanciaCentro = Vector2.Distance(new Vector2(x, y), centro) / radioMaximo;
                distanciaCentro = Mathf.Clamp01(distanciaCentro); // entre 0 y 1

                // Isla: el valor final se reduce según la distancia al centro
                float valorFinal = ruido - Mathf.Pow(distanciaCentro, 2f);

                // Umbral para determinar tierra o agua
                mapaTiles[x, y] = (valorFinal > 0.015f) ? 2 : 0;
            }
        }

        GenerarCostas(ancho, alto);
        GenerarLagos(ancho, alto);
    }

    void GenerarLagos(int ancho, int alto)
    {
        // Ajusta estos valores para controlar el tamaño y la cantidad de lagos/rios
        float probabilidadLago = 0.2f; // 5% de probabilidad de que una tile se convierta en agua para un lago
        float ruidoEscala = 5f; // Escala del ruido

        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                // Si es tierra (2), decidimos si hacer un lago o un río
                if (mapaTiles[x, y] == 2 || mapaTiles[x, y] == 1)
                {
                    // Usamos ruido para generar lagos aleatorios
                    float xCoord = (float)x / ancho * ruidoEscala;
                    float yCoord = (float)y / alto * ruidoEscala;
                    float ruido = Mathf.PerlinNoise(xCoord, yCoord);

                    // Si la tile está cerca de un valor bajo en el ruido, creamos un lago
                    if (ruido < probabilidadLago)
                    {
                        mapaTiles[x, y] = 0; // Convierte la tile en agua (lago)
                    }

                }
            }
        }
    }

    void GenerarCostas(int ancho, int alto)
    {
        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                if (mapaTiles[x, y] == 2)
                {
                    bool adyacenteAgua = false;
                    bool adyacenteArena = false;

                    int[,] direcciones = new int[,] {
                        { 0, 1 },  // arriba
                        { 1, 0 },  // derecha
                        { 0, -1 }, // abajo
                        { -1, 0 }  // izquierda
                    };

                    for (int i = 0; i < 4; i++)
                    {
                        int nx = x + direcciones[i, 0];
                        int ny = y + direcciones[i, 1];

                        if (nx >= 0 && nx < ancho && ny >= 0 && ny < alto)
                        {
                            if (mapaTiles[nx, ny] == 0)
                                adyacenteAgua = true;
                            else if (mapaTiles[nx, ny] == 1)
                                adyacenteArena = true;
                        }
                    }

                    if (adyacenteAgua)
                    {
                        mapaTiles[x, y] = 1;
                    }
                    else if (adyacenteArena && Random.value < 0.25f)
                    {
                        mapaTiles[x, y] = 1;
                    }
                }
            }
        }
    }



    IEnumerator InstanciarMapaCoroutine(int ancho, int alto)
    {
        int batchSize = 20; // cuántos voxels instanciar antes de ceder el frame
        int count = 0;

        for (int x = 0; x < ancho; x++)
        {
            for (int y = 0; y < alto; y++)
            {
                int tipo = mapaTiles[x, y];

                Vector3 posicion = new Vector3(x, 0, y);
                GameObject prefab;
                TileType tipoDeTile;

                switch (tipo)
                {
                    case 0:
                        prefab = aquaTile;
                        tipoDeTile = TileType.Agua;
                        break;
                    case 1:
                        prefab = arenaTile;
                        tipoDeTile = TileType.Arena;
                        break;
                    default:
                        prefab = prefabTile;
                        tipoDeTile = TileType.Tierra;
                        break;
                }

                GameObject tileGO = Instantiate(prefab, posicion, Quaternion.identity, contenedorMapa);
                Tile compTile = tileGO.GetComponent<Tile>();
                if (compTile != null)
                {
                    compTile.Posicion = new Vector2Int(x, y);
                    compTile.TipoDeTile = tipoDeTile;
                    compTile.Contenido = null;
                    tilesPorPosicion[compTile.Posicion] = compTile;
                }

                count++;
                if (count >= batchSize)
                {
                    count = 0;
                    yield return null;  // cede el frame para que Unity procese renderizado, etc.
                }
            }
        }
    }


    public void GuardarProyecto(string nombreArchivo)
    {
        MapaData mapaData = new MapaData();

        foreach (var kvp in tilesPorPosicion)
        {
            Tile tile = kvp.Value;
            TileData tileData = new TileData
            {
                x = tile.Posicion.x,
                y = tile.Posicion.y,
                tipo = tile.TipoDeTile,
                contenido = null
            };

            if (tile.Contenido != null)
            {
                var estructura = tile.Contenido;

                tileData.contenido = new EstructuraData
                {
                    tipo = estructura.GetType().Name,
                    vida = Mathf.RoundToInt(estructura.vida),
                    enConstruccion = estructura.enConstruccion,
                    tiempoConstruccion = estructura.tiempoConstruccion,
                    ataca = estructura.ataca,
                    daño = estructura.daño,
                    trabajadores = estructura.trabajadores,
                    nivel = estructura.nivel
                };
            }

            mapaData.tiles.Add(tileData);
        }

        string json = JsonUtility.ToJson(mapaData, true); // 'true' para formato legible

        string path = Path.Combine(Application.dataPath, nombreArchivo + ".json");
        File.WriteAllText(path, json);

        Debug.Log("Proyecto guardado en: " + path);
    }

    void CargarProyecto(string nombreArchivo)
    {
        string path = Path.Combine(Application.dataPath, nombreArchivo + ".json");

        if (!File.Exists(path))
        {
            Debug.LogError("Archivo no encontrado: " + path);
            return;
        }

        string json = File.ReadAllText(path);
        MapaData mapaData = JsonUtility.FromJson<MapaData>(json);

        foreach (TileData tileData in mapaData.tiles)
        {
            Vector2Int pos = new Vector2Int(tileData.x, tileData.y);

            if (!tilesPorPosicion.ContainsKey(pos))
            {
                GameObject prefab;
                switch (tileData.tipo)
                {
                    case TileType.Agua:
                        prefab = aquaTile;
                        break;
                    case TileType.Arena:
                        prefab = arenaTile;
                        break;
                    default:
                        prefab = prefabTile;
                        break;
                }
                Vector3 posicion = new Vector3(tileData.x, 0, tileData.y);
                GameObject tileGO = Instantiate(prefab, posicion, Quaternion.identity, contenedorMapa);
                Tile compTile = tileGO.GetComponent<Tile>();
                if (compTile != null)
                {
                    compTile.Posicion = new Vector2Int(tileData.x, tileData.y);
                    compTile.TipoDeTile = tileData.tipo;
                    compTile.Contenido = null;
                    tilesPorPosicion[compTile.Posicion] = compTile; // lo guardás en el diccionario

                }
            }
                
                Tile tile = tilesPorPosicion[pos];
                tile.TipoDeTile = tileData.tipo;
            

            // Si hay estructura, instanciarla (esto depende de tus prefabs)
            if (tileData.contenido != null && !string.IsNullOrEmpty(tileData.contenido.tipo))
            {
                GameObject prefab = ObtenerPrefabPorTipo(tileData.contenido.tipo); 
                if (prefab != null)
                {
                    GameObject estructuraGO = GameObject.Instantiate(prefab, new Vector3(tileData.x, 0.8f, tileData.y), Quaternion.identity);
                    Estructura estructura = estructuraGO.GetComponent<Estructura>();

                    estructura.vida = tileData.contenido.vida;
                    estructura.enConstruccion = tileData.contenido.enConstruccion;
                    estructura.tiempoConstruccion = tileData.contenido.tiempoConstruccion;
                    estructura.ataca = tileData.contenido.ataca;
                    estructura.daño = tileData.contenido.daño;
                    estructura.trabajadores = tileData.contenido.trabajadores;
                    estructura.nivel = tileData.contenido.nivel;

                    tile.Contenido = estructura;
                }

              
            }

        }

        Debug.Log("Proyecto cargado desde: " + path);
    }
    GameObject ObtenerPrefabPorTipo(string tipo)
    {
        switch (tipo)
        {
            case "Arbol": return arbolPrefab;
            case "Piedra": return piedraPrefab;
            // Agrega más según tus prefabs
            default: return null;
        }
    }

}

public enum TileType { Tierra, Agua, Arena }


