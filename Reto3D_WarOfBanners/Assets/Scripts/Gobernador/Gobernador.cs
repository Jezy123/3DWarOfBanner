using System.Collections.Generic;
using UnityEngine;

public class Gobernador : MonoBehaviour
{
    [SerializeField] private Inventario inventario;

    private UIGobernador uiGobernador;

    private Queue<Peticion> peticiones = new();
    private Peticion peticionActual;

    void Start()
    {
        InicializarPeticiones();
        uiGobernador = FindObjectOfType<UIGobernador>(); // busca la UI
    }

    void OnEnable()
    {
        TiempoJuego.eventoAnual += HacerPeticion;
        TiempoJuego.eventoMensual += VerificarExpiracion;
        TiempoJuego.eventoDiario += ActualizarCuentaRegresiva;
    }

    void OnDisable()
    {
        TiempoJuego.eventoAnual -= HacerPeticion;
        TiempoJuego.eventoMensual -= VerificarExpiracion;
        TiempoJuego.eventoDiario -= ActualizarCuentaRegresiva;
    }

    private void ActualizarCuentaRegresiva()
    {
        uiGobernador?.ActualizarUI();
    }

    // Funcion que almacena la lista de peticiones que van a salir
    void InicializarPeticiones()
    {
        peticiones.Enqueue(new Peticion("El gobernador exige su tributo anual, entrega: \n - 20 madera \n - 5 piedra", new()
        {
            { Recursos.Madera, 20 },
            { Recursos.Piedra, 5 },
        }));

        peticiones.Enqueue(new Peticion("El gobernador exige su tributo anual, entrega: \n - 45 comida", new()
        {
            { Recursos.Comida, 45 }
        }));

        peticiones.Enqueue(new Peticion("El gobernador exige su tributo anual, entrega: \n - 50 madera \n -20 piedra \n - 5 hierro", new()
        {
            { Recursos.Madera, 50 },
            { Recursos.Piedra, 20 },
            { Recursos.Hierro, 5 }
        }));

        peticiones.Enqueue(new Peticion("El gobernador exige su tributo anual, entrega: \n - 70 comida", new()
        {
            { Recursos.Comida, 70 }
        }));

        peticiones.Enqueue(new Peticion("El gobernador exige su tributo anual, entrega: \n - 50 madera \n - 20 piedra \n - 5 hierro", new()
        {
            { Recursos.Madera, 50 },
            { Recursos.Piedra, 20 },
            { Recursos.Hierro, 5 }
        }));
    }

    void HacerPeticion()
    {
        if (peticiones.Count == 0)
        {
            peticionActual = null;
            Debug.Log("[GOBERNADOR] Ya no hay más peticiones.");
            return;
        }

        peticionActual = peticiones.Dequeue();
        Debug.Log($"[GOBERNADOR] Nueva petición: {peticionActual.descripcion}");

        uiGobernador?.ActualizarUI();
    }

    public bool HayPeticionActiva()
    {
        if (peticionActual == null) {
            return false;
        } else {
            return true;
        }
    }

    public string GetDescripcionPeticionActual()
    {
        return peticionActual?.descripcion ?? "No hay petición activa.";
    }

    public int GetDiasRestantesPeticion()
    {
        return peticionActual?.DiasRestantes() ?? 0;
    }

    public bool CompletarPeticionActual()
    {
        if (peticionActual == null){
            return false;
        }
        bool completada = inventario.RemoveRecursosLote(peticionActual.recursosRequeridos);

        if (completada)
        {
            Debug.Log("[GOBERNADOR] Petición completada por el jugador.");
            peticionActual = null;
        }

        return completada;
    }

    private bool PeticionExpirada()
    {
        if (peticionActual == null) return false;

        return TiempoJuego.Instance.mesActual > 3; // Maximo hasta el mes 3 para cumplir la peticion
    }

    private void VerificarExpiracion()
    {
         if (PeticionExpirada())
        {
            Debug.Log("[GOBERNADOR] La petición ha expirado.");

            // Penalización: quitar la mitad de todos los recursos
            inventario.ReducirRecursosAMitad();

            peticionActual = null;
            uiGobernador?.PeticionExpiradaMensaje();
        }
    }


}
