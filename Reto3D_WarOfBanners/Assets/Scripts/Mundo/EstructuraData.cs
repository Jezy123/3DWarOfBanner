using UnityEngine;

[System.Serializable]
public class EstructuraData
{
    public string tipo;  // Tipo de estructura (por ejemplo, "Casa", "Fábrica")
    public int vida;  // Vida de la estructura
    public bool enConstruccion;  // ¿Está en construcción?
    public int tiempoConstruccion;  // Tiempo restante para terminar la construcción
    public bool ataca;  // ¿La estructura tiene capacidad de atacar?
    public int daño;  // Daño que causa la estructura si ataca
    public int trabajadores;  // Número de trabajadores asignados
    public int nivel;  // Nivel de la estructura
}
