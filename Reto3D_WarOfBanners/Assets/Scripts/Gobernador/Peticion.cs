using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Peticion
{
    public string descripcion;
    public Dictionary<Recursos, int> recursosRequeridos;
    public int mesCreacion;


    public Peticion(string descripcion, Dictionary<Recursos, int> recursosRequeridos)
    {
        this.descripcion = descripcion;
        this.recursosRequeridos = recursosRequeridos;
        this.mesCreacion = TiempoJuego.Instance.mesActual;
    }

    public int DiasRestantes()
    {
        int mesLimite = mesCreacion + 3;
        int diasTotalesRestantes = ((mesLimite - TiempoJuego.Instance.mesActual) * 12) - (TiempoJuego.Instance.diaActual - 1);
        return Mathf.Max(diasTotalesRestantes, 0);
    }
}
