using System.Collections.Generic;
using Estructuras;
using UnityEngine;

public class GestorEstructuras : MonoBehaviour
{
    public static GestorEstructuras Instancia;
    //Para cargar todos los enemigos
  
    //
    public List<Ayuntamiento> todosLosAyuntamientos= new List<Ayuntamiento>();
    public List<Huerto> todasLosHuertos= new List<Huerto>();
    public List<Mina> todasLasMinas= new List<Mina>();
    public List<Forja> todasLasForjas= new List<Forja>();
    public List<Hospital> todasLosHospitales= new List<Hospital>();
    public List<Estructura> todasLasEstructuras = new List<Estructura>();
    public List<Camino> todasLosCaminos = new List<Camino>();
    public List<Lechugas> todasLasLechugas = new List<Lechugas>();
    public List<Almacen> todosLosAlmacenes = new List<Almacen>();
    public List<Murallas> todasLasMurallas = new List<Murallas>();
    public List<Casa> todasLasCasas = new List<Casa>();
    public List<CasaGrande> todasLasCasasGrandes = new List<CasaGrande>();
    public List<TorreArc> todasLasTorresArc = new List<TorreArc>();
    public List<Lenador> todosLosLenadores = new List<Lenador>();
    public List<Hospital> todosLosHospitales = new List<Hospital>();

    void Awake()
    {
        Instancia = this;
    }

    void start()
    {
        ActualizarListaGeneral();
    }
    
    public void ActualizarListaGeneral()
    {
        todasLasEstructuras.Clear(); // Evitar duplicados
        //Posibilidad de ordenar
        todasLasEstructuras.AddRange(todasLosHuertos);
        todasLasEstructuras.AddRange(todosLosLenadores);
        todasLasEstructuras.AddRange(todasLasMinas);
        todasLasEstructuras.AddRange(todasLasForjas);
        todasLasEstructuras.AddRange(todasLosHospitales);
        todasLasEstructuras.AddRange(todosLosAlmacenes);
        todasLasEstructuras.AddRange(todasLasLechugas);
        todasLasEstructuras.AddRange(todosLosAyuntamientos);
        todasLasEstructuras.AddRange(todasLasMurallas);
        todasLasEstructuras.AddRange(todasLasCasas);
        todasLasEstructuras.AddRange(todasLasTorresArc);


    }

    public Estructura BuscarTrabajoDisponible()
    {
        ActualizarListaGeneral();
        foreach (Estructura e in todasLasEstructuras)
        {
            if (e.trabajadores < e.trabajadoresMaximos)
            {
                return e;
            }
        }
        return null;
    }
    
}
