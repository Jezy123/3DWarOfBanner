using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


/*public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Canciones")]
    public AudioClip[] cancionesNormales;
    public AudioClip cancionCombate;

    [Header("Fade Settings")]
    public float fadeDuration = 1f;

    private AudioSource audioSource;
    private int indiceCancionActual = 0;
    private bool enCombate = false;
    private bool cambiandoCancion = false;

    private float duracionCancion = 0f;
    private float tiempoInicioCancion = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        if (cancionesNormales.Length > 0)
            StartCoroutine(FadeToNewSong(cancionesNormales[indiceCancionActual]));
    }

    private void Update()
    {
        if (!audioSource.isPlaying && !enCombate && !cambiandoCancion)
        {
            indiceCancionActual++;
            if (indiceCancionActual >= cancionesNormales.Length)
                indiceCancionActual = 0;  // Reinicia ciclo

            StartCoroutine(FadeToNewSong(cancionesNormales[indiceCancionActual]));
        }

        if (audioSource.isPlaying && !enCombate && !cambiandoCancion)
        {
            float tiempoTranscurrido = Time.time - tiempoInicioCancion;
            float tiempoRestante = Mathf.Max(0f, duracionCancion - tiempoTranscurrido);

            int minutos = Mathf.FloorToInt(tiempoRestante / 60f);
            int segundos = Mathf.FloorToInt(tiempoRestante % 60f);

            Debug.Log($" Siguiente canción en: {minutos:00}:{segundos:00}");
        }
    }

    private IEnumerator FadeToNewSong(AudioClip nuevaCancion)
    {
        cambiandoCancion = true;

        for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = 1 - t / fadeDuration;
            yield return null;
        }

        audioSource.Stop();
        audioSource.clip = nuevaCancion;
        audioSource.Play();

        duracionCancion = nuevaCancion.length;
        tiempoInicioCancion = Time.time;

        for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = t / fadeDuration;
            yield return null;
        }

        audioSource.volume = 1f;
        cambiandoCancion = false;
    }

    public void ActivarMusicaCombate()
    {
        if (enCombate || cancionCombate == null) return;

        enCombate = true;
        StartCoroutine(FadeToNewSong(cancionCombate));
    }

    public void VolverMusicaNormal()
    {
        if (!enCombate) return;

        enCombate = false;
        StartCoroutine(FadeToNewSong(cancionesNormales[indiceCancionActual]));
    }
}*/


public class MusicManager : MonoBehaviour
{

    [Header("Música de escenas")]
    public AudioClip cancionMenu;

    public static MusicManager Instance;

    [Header("Canciones")]
    public AudioClip[] cancionesNormales;
    public AudioClip cancionCombate;

    [Header("Fade Settings")]
    public float fadeDuration = 1f;

    private AudioSource audioSource;
    private int indiceCancionActual = 0;
    public bool enCombate = false;
    private bool cambiandoCancion = false;

    private float duracionCancion = 0f;
    private float tiempoInicioCancion = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
        audioSource.playOnAwake = false;
    }

private void Start()
{
    string nombreEscena = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

    if (nombreEscena == "MenuInicio")
    {
        StartCoroutine(FadeToNewSong(cancionMenu));
    }
    else if (nombreEscena == "Scene")
    {
        if (cancionesNormales.Length > 0)
            StartCoroutine(FadeToNewSong(cancionesNormales[indiceCancionActual]));

    }
}


    private void Update()
    {
    
        if (!audioSource.isPlaying && !enCombate && !cambiandoCancion)
        {
            indiceCancionActual++;
            if (indiceCancionActual >= cancionesNormales.Length)
                indiceCancionActual = 0;  // Reinicia ciclo

            StartCoroutine(FadeToNewSong(cancionesNormales[indiceCancionActual]));
        }

        if (audioSource.isPlaying && !enCombate && !cambiandoCancion)
        {
            float tiempoTranscurrido = Time.time - tiempoInicioCancion;
            float tiempoRestante = Mathf.Max(0f, duracionCancion - tiempoTranscurrido);

            int minutos = Mathf.FloorToInt(tiempoRestante / 60f);
            int segundos = Mathf.FloorToInt(tiempoRestante % 60f);

           
        }
    }

    private IEnumerator FadeToNewSong(AudioClip nuevaCancion)
    {
        cambiandoCancion = true;

        for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = 1 - t / fadeDuration;
            yield return null;
        }

        audioSource.Stop();
        audioSource.clip = nuevaCancion;
        audioSource.Play();

        duracionCancion = nuevaCancion.length;
        tiempoInicioCancion = Time.time;

        for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = t / fadeDuration;
            yield return null;
        }

        audioSource.volume = 1f;
        cambiandoCancion = false;
    }

    public void ActivarMusicaCombate()
    {
        if (enCombate || cancionCombate == null) return;

        enCombate = true;
        StartCoroutine(FadeToNewSong(cancionCombate));
    }

    public void VolverMusicaNormal()
    {
        if (!enCombate) return;

        enCombate = false;
        StartCoroutine(FadeToNewSong(cancionesNormales[indiceCancionActual]));
    }
}