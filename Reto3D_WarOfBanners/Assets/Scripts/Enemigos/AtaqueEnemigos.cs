using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using TMPro.Examples;

public class AtaqueEnemigos : MonoBehaviour
{
    public NavMeshSurface navmeshEnemigo;
    public int dificultad ;

    public GameObject goblinPrefab;
    public GameObject golemPrefab;

    public Transform[] spawnPoints;
    public MusicManager musicManager;
    public int enemigosVivos = 0;
    public GameObject ataqueCanvas;
    private bool mostrandoCanvas = false;
    private CanvasGroup canvasGroup;

    void Start()
    {
        dificultad = 3;
        TiempoJuego.eventoMensual += InstanciarEnemigosSegunDificultad;
        musicManager = FindObjectOfType<MusicManager>();
        canvasGroup = ataqueCanvas.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = ataqueCanvas.AddComponent<CanvasGroup>();
        }

        ataqueCanvas.SetActive(false);

    }
    void Update()
    {
        if(enemigosVivos == 0)
        {

            musicManager.VolverMusicaNormal();
            mostrandoCanvas = false;

        }
        else if (!mostrandoCanvas)
        {
            musicManager.ActivarMusicaCombate();
            StartCoroutine(MostrarCanvasConFade());
        }
    }
    IEnumerator MostrarCanvasConFade()
    {
        mostrandoCanvas = true;
        ataqueCanvas.SetActive(true);
        canvasGroup.alpha = 0f;

        // FADE IN
        float duracionFade = 1f;
        for (float t = 0; t < duracionFade; t += Time.deltaTime)
        {
            canvasGroup.alpha = t / duracionFade;
            yield return null;
        }
        canvasGroup.alpha = 1f;

        // ESPERA 5 SEGUNDOS
        yield return new WaitForSeconds(5f);

        // FADE OUT
        for (float t = 0; t < duracionFade; t += Time.deltaTime)
        {
            canvasGroup.alpha = 1f - t / duracionFade;
            yield return null;
        }
        canvasGroup.alpha = 0f;
        ataqueCanvas.SetActive(false);

    }
    public void IniciarNavMesh()
    {
        // Buscar la superficie de navegación correcta
        var superficies = FindObjectsOfType<NavMeshSurface>();
        foreach (var surface in superficies)
        {
            if (surface.name == "NavMeshEnemigo")
            {
                navmeshEnemigo = surface;
                break;
            }
        }

        // Buscar todos los tiles con el tag "ArenaSpawn"
        List<Transform> puntosSpawn = new List<Transform>();
        foreach (var tile in FindObjectsOfType<Tile>())
        {
            if (tile.CompareTag("ArenaSpawn"))
            {
                puntosSpawn.Add(tile.transform);
            }
        }

        spawnPoints = puntosSpawn.ToArray();
        StartCoroutine(DelayedNavMeshBuild());
        
    }

    IEnumerator DelayedNavMeshBuild()
    {
        yield return null;
        navmeshEnemigo.BuildNavMesh(); 
    }
    public void InstanciarEnemigosSegunDificultad()
    {
             int cantidadGolems = dificultad / 6;
        int cantidadGoblins = dificultad / 3;

        Debug.Log($"Dificultad: {dificultad}, Goblins: {cantidadGoblins}, Golems: {cantidadGolems}");

        for (int i = 0; i < cantidadGoblins; i++)
            InstanciarEnemigo(goblinPrefab);

        for (int i = 0; i < cantidadGolems; i++)
            InstanciarEnemigo(golemPrefab);

        // No modifiques la dificultad aqu� si no lo necesitas
    }


    void InstanciarEnemigo(GameObject prefab)
    {
        if (spawnPoints.Length == 0) return;
        enemigosVivos++;
        Transform punto = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(prefab, punto.position, punto.rotation);
    }

}

