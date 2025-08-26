using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class TiempoJuego : MonoBehaviour
{
    // Eventos
    public static event Action eventoDiario;
    public static event Action eventoCadaDosDias;
    public static event Action eventoMensual;
    public static event Action eventoAnual;

    public static TiempoJuego Instance { get; private set; }

    // Fecha del juego
    public int diaActual = 1;
    public int mesActual = 1;
    public int anoActual = 1;
    public float segundosReales;
    private float guardarSegundosReales;

    private float timer = 0f;
    public float Timer => timer;
    
    // Textos donde se muestra la fecha
    public TextMeshProUGUI textoDia;
    public TextMeshProUGUI textoMes;
    public TextMeshProUGUI textoAno;

    private Inventario inventario; // Referencia al script Inventario

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    void Start ()  
    {
        ActualizarTextoTiempo(); // Iniciamos la fecha
        inventario = FindFirstObjectByType<Inventario>();
        guardarSegundosReales = segundosReales;
    }


    void Update()
    {
        timer += Time.deltaTime;
        // Debug.Log(timer);

        if (timer >= segundosReales)
        {
            timer = 0f;
            diaActual++;
            
            // Lanzamos el evento
            eventoDiario?.Invoke();
            if (diaActual % 2 == 0) {
                eventoCadaDosDias?.Invoke();
            }
            
            // Controla el paso del mes y reinicia los dias
            if (diaActual > 12)
            {
                diaActual = 1;
                mesActual++;
                eventoMensual?.Invoke();
            }
            
            // Controla el paso del año y reinicia los meses
            if (mesActual > 4)
            {
                mesActual = 1;
                anoActual++;
                eventoAnual?.Invoke();
            }

            ActualizarTextoTiempo(); // Solo se llama si cambia la fecha
        }
    }
    
    // Esta funcion cambia el texto del canvas
    void ActualizarTextoTiempo()
    {
        textoDia.text = $"Día: {diaActual}";
        textoMes.text = $"Mes: {mesActual}";
        textoAno.text = $"Año: {anoActual}";
    }

    // Esta funcion cambia la velocidad a la que pasan los dias
    public void CambiarVelocidad(int multiplicador)
    {
        // Evita dividir por cero
        if (multiplicador <= 0) multiplicador = 1;

        // Cambia el tiempo según la velocidad seleccionada
        segundosReales = guardarSegundosReales / multiplicador;
        Debug.Log("Velocidad cambiada a x" + multiplicador + " (segundos por día: " + segundosReales + ")");
    }
}