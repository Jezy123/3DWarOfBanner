using UnityEngine;

namespace Estructuras
{
    public class Hospital : Estructura
    {
        void Start()
        {
            GestorEstructuras.Instancia.todosLosHospitales.Add(this);
            enConstruccion = true;
            tiempoConstruccion = 0;
            diasParaConstruir = 5;
            diasConstruccionRestantes = diasParaConstruir;
            vida = 0f;
            ataca = false;
            trabajadores = 0;
            nivel = 1;
            TiempoJuego.eventoDiario += ProcesoConstruccion;
        }
        
        void OnDestroy()
        {
            GestorEstructuras.Instancia.todosLosHospitales.Remove(this);
            GestorEstructuras.Instancia.ActualizarListaGeneral();


        }
    }
}
