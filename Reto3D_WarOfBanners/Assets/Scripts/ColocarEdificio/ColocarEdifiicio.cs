using System;
using System.Collections.Generic;
using Estructuras;
using UnityEngine;
using UnityEngine.EventSystems;

public class ColocarEdificio : MonoBehaviour
{
    public bool modoColocacionActivo = false;
    public bool modoDestruirActivo = false;
    public GenerarMundo generadorMundo; // Controlador del mundo
    public GameObject piedraPrefab;
    public GameObject carbonPrefab;
    public GameObject hierroPrefab;

    public GameObject arbolPrefab;
    public GameObject forjaPrefab;
    public GameObject caminoPrefab;
    public GameObject test2x2;
    public GameObject ayuntamientoPrefab;
    public GameObject campamentoPrefab;
    public GameObject cuartelPrefab;
    public GameObject hospitalPrefab;
    public GameObject casaPrefab;
    public GameObject casaGrandePrefab;
    public GameObject lenadorPrefab;
    public GameObject torreArcPrefab;
    public GameObject torreMadera;
    public GameObject almacenPrefab;
    public GameObject almacenComidaPrefab;
    public GameObject murallaPrefab;
    public GameObject huertoPrefab;
    public GameObject minaPrefab;
    public GameObject canvasPrincipal;
    public GameObject highlightObject; // Asignar en Inspector
    public GameObject highlightObject2; // Asignar en Inspector
    public GameObject highlightObject3; // Asignar en Inspector

    public Inventario inventario; // Asignar en Inspector
    public GestorConstruccion gestorConstruccion; // Asignar en Inspector

    private GameObject prefabSeleccionado; // Prefab seleccionado para construir
    private Estructura estructuraTemp;
    public bool pulsadoDestruir;
    public void ActivarModoColocar() => modoColocacionActivo = true;
    public void DesactivarModoColocar() => modoColocacionActivo = false;

    public int maderaCoste;
    public int carbonCoste;
    public int hierroCoste;
    public int piedraCoste;

    // Métodos para seleccionar prefabs (resumidos)
    public void SeleccionarPiedra() => SeleccionarEstructura(piedraPrefab);
    public void SeleccionarLenador() => SeleccionarEstructura(lenadorPrefab);
    public void SeleccionarArbol() => SeleccionarEstructura(arbolPrefab);
    public void SeleccionarForja() => SeleccionarEstructura(forjaPrefab);
    public void SeleccionarPiedra2x2() => SeleccionarEstructura(test2x2);
    public void SeleccionarAyuntamiento() => SeleccionarEstructura(ayuntamientoPrefab);
    public void SeleccionarCuartel() => SeleccionarEstructura(cuartelPrefab);
    public void SeleccionarCamino() => SeleccionarEstructura(caminoPrefab);
    public void SeleccionarHospital() => SeleccionarEstructura(hospitalPrefab);
    public void SeleccionarHuerto() => SeleccionarEstructura(huertoPrefab);
    public void SeleccionarMina() => SeleccionarEstructura(minaPrefab);
    public void SeleccionarCasa() => SeleccionarEstructura(casaPrefab);
    public void SeleccionarCasaGrande() => SeleccionarEstructura(casaGrandePrefab);
    public void SeleccionarAlmacen() => SeleccionarEstructura(almacenPrefab);
    public void SeleccionarAlmacenComida() => SeleccionarEstructura(almacenComidaPrefab);

    public void SeleccionarMuralla() => SeleccionarEstructura(murallaPrefab);
    public void SeleccionarTorreArc() => SeleccionarEstructura(torreArcPrefab);
    public void SeleccionarTorreMadera() => SeleccionarEstructura(torreMadera);
    public void DestruirEdificio()
    {
        modoColocacionActivo = false;
        modoDestruirActivo = true;
    }

    private void SeleccionarEstructura(GameObject prefab)
    {

        prefabSeleccionado = prefab;
        modoColocacionActivo = true;
        modoDestruirActivo = false;
        estructuraTemp = prefabSeleccionado.GetComponent<Estructura>();
    }

    private bool EsValidoColocarMina(Tile tile)
    {
        if (tile == null) return false;
        Estructura estructuraEnTile = tile.Contenido;
        return estructuraEnTile != null &&
               (estructuraEnTile.GetType() == piedraPrefab.GetComponent<Estructura>().GetType() ||
                estructuraEnTile.GetType() == carbonPrefab.GetComponent<Estructura>().GetType() ||
                estructuraEnTile.GetType() == hierroPrefab.GetComponent<Estructura>().GetType());
    }

    private float tiempoUltimaInstancia;
    public float intervaloColocacion = 0.05f; // medio segundo entre instancias

    public void Desactivar()
    {
        modoColocacionActivo = false;
        modoDestruirActivo = false;
    }
    void Update()
    {
        if (!modoColocacionActivo)
        {
            highlightObject.transform.position += new Vector3(100, -100, 100);
            highlightObject2.transform.position += new Vector3(100, -100, 100);
            highlightObject3.transform.position += new Vector3(100, -100, 100);
        }
        if (modoColocacionActivo && prefabSeleccionado != null)
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, ~0, QueryTriggerInteraction.Ignore))
            {
                Tile tile = hit.collider.GetComponent<Tile>();
                if (tile == null) return;

                Vector2Int tamano = estructuraTemp.tamano;
                if (tamano == new Vector2Int(1, 1))
                {
                    highlightObject.transform.position = tile.transform.position;

                    if (Input.GetMouseButton(0) && Time.time - tiempoUltimaInstancia >= intervaloColocacion)
                    {

                        // Conseguir coste de construcción del prefab seleccionado
                        CosteConstruccionSO coste = prefabSeleccionado.GetComponent<Estructura>()?.costeConstruccion;
                        Vector3 posicion = tile.transform.position + Vector3.up * 0.5f;

                      
                        
                       
                            Debug.Log("No tienes suficientes recursos para construir.");

                            tiempoUltimaInstancia = Time.time;

                            bool esMina = estructuraTemp is Mina;
                            if (esMina)
                            {
                                if (EsValidoColocarMina(tile))
                                {
                                    if (gestorConstruccion.IntentarConstruir(coste, prefabSeleccionado, posicion))
                                    {
                                        highlightObject.transform.position += new Vector3Int(100, -100, 100);

                                        GameObject piedraGO = tile.Contenido.gameObject;
                                        piedraGO.SetActive(false);

                                        posicion = tile.transform.position + Vector3.up * 0.5f;
                                        GameObject go = Instantiate(prefabSeleccionado, posicion, Quaternion.identity);
                                        Estructura nuevaMina = go.GetComponent<Estructura>();

                                        tile.Contenido = nuevaMina;
                                        nuevaMina.tilesOcupados.Add(tile);

                                        if (nuevaMina is Mina mina)
                                        {
                                            mina.piedraReemplazada = piedraGO;
                                        }
                                    }
                                   
                                }
                                else
                                {
                                    Debug.Log("Solo puedes construir una mina sobre una piedra.");
                                }
                            }
                            else if (tile.Contenido == null && tile.TipoDeTile == TileType.Tierra)
                            {
                                if (gestorConstruccion.IntentarConstruir(coste, prefabSeleccionado, posicion))
                                {
                                    highlightObject.transform.position += new Vector3Int(100, -100, 100);

                                    posicion = tile.transform.position + Vector3.up * 0.5f;
                                    GameObject go = Instantiate(prefabSeleccionado, posicion, Quaternion.identity);
                                    Estructura estructura = go.GetComponent<Estructura>();
                                    if (estructura != null)
                                    {
                                        tile.Contenido = estructura;
                                        estructura.tilesOcupados.Add(tile);
                                    }
                                }
                              

                            }
                        
                    }
                }
                else
                {
                    if (tamano == new Vector2Int(2, 2))
                        highlightObject2.transform.position = tile.transform.position;
                    else
                        highlightObject3.transform.position = tile.transform.position;

                    if (Input.GetMouseButtonDown(0) && tile.Contenido == null && tile.TipoDeTile == TileType.Tierra)
                    {
                        bool espacioDisponible = true;
                        List<Tile> tilesSeleccionados = new List<Tile>();

                        for (int dx = 0; dx < tamano.x; dx++)
                        {
                            for (int dy = 0; dy < tamano.y; dy++)
                            {
                                Vector2Int offset = (tamano.x == 3)
                                    ? new Vector2Int(dx - 1, dy - 1)
                                    : // Centrado para 3x3
                                    new Vector2Int(dx, dy); // Normal para 2x2

                                Tile t = generadorMundo.BuscarTileEnPosicion(tile.Posicion.x + offset.x,
                                    tile.Posicion.y + offset.y);
                                if (t == null || t.Contenido != null || t.TipoDeTile != TileType.Tierra)
                                {
                                    espacioDisponible = false;
                                    break;
                                }

                                tilesSeleccionados.Add(t);
                            }

                            if (!espacioDisponible) break;
                        }

                        if (espacioDisponible)
                        {

                            CosteConstruccionSO coste = prefabSeleccionado.GetComponent<Estructura>()
                                ?.costeConstruccion;

                            

                            // Posicionar el centro correctamente

                            Vector3 centro = (tamano.x == 3)
                                ? tile.transform.position + new Vector3(0, 1.2f, 0)
                                : // Centrado para 3x3
                                tile.transform.position +
                                new Vector3(0.55f, 1.2f, 0.55f); // Ligeramente desplazado para 2x2

                            bool exito = gestorConstruccion.IntentarConstruir(coste, prefabSeleccionado, centro);


                            if (exito)
                            {
                                GameObject go = Instantiate(prefabSeleccionado, centro, Quaternion.identity); 
                                Estructura estructura = go.GetComponent<Estructura>();
                                if (estructura != null)
                                {

                                    for (int dx = 0; dx < tamano.x; dx++)
                                    {
                                        for (int dy = 0; dy < tamano.y; dy++)
                                        {
                                            Vector2Int offset = (tamano.x == 3)
                                                ? new Vector2Int(dx - 1, dy - 1)
                                                : new Vector2Int(dx, dy);

                                            Tile t = generadorMundo.BuscarTileEnPosicion(tile.Posicion.x + offset.x, tile.Posicion.y + offset.y);
                                            if (t != null)
                                            {
                                                t.Contenido = estructura;
                                                estructura.tilesOcupados.Add(t);
                                            }
                                        }
                                    }
                                }

                            }
                            else
                            {
                                modoColocacionActivo = false;
                                highlightObject2.transform.position += new Vector3(100, -100, 100);
                                highlightObject3.transform.position += new Vector3(100, -100, 100);
                                Debug.Log("No tienes suficientes recursos para construir.");
                            }
                        }

                        if (tamano.x == 3 && espacioDisponible)
                        {
                            prefabSeleccionado = null;
                            modoColocacionActivo = false;
                            canvasPrincipal.active = true;

                        }
                    }
                }
                    // El resto de colocaci�n para 2x2 o 3x3 puede quedar con GetMouseButtonDown
                }
            }

            // La parte de destrucci�n no necesita cambiar


            else if (modoDestruirActivo)
            {
                if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0))
                {
                    Ray ray2 = Camera.main.ScreenPointToRay(Input.mousePosition);
                    if (Physics.Raycast(ray2, out RaycastHit hit2, 100f, ~0, QueryTriggerInteraction.Ignore))
                    {
                        pulsadoDestruir = true;
                        Estructura estructura = hit2.collider.GetComponent<Estructura>();
                        if (estructura != null)
                        {
                            foreach (Tile tile in estructura.tilesOcupados)
                            {
                                tile.Contenido = null;

                                // Si es una mina, reactivamos la piedra
                                if (estructura is Mina mina && mina.piedraReemplazada != null)
                                {
                                    mina.piedraReemplazada.SetActive(true);
                                    Estructura piedra = mina.piedraReemplazada.GetComponent<Estructura>();
                                    tile.Contenido = piedra;
                                    piedra.tilesOcupados.Clear();
                                    piedra.tilesOcupados.Add(tile);
                                }
                            }

                        estructura.Destruir();
                        }
                    }
                }
                else if (pulsadoDestruir)
                {
                    modoDestruirActivo = false;
                    pulsadoDestruir = false;
                }
            }
        }
    }
