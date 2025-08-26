using System;
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public enum Recursos
{
    Madera,
    Piedra,
    Carbon,
    Hierro,
    MenaHierro,
    Aldeanos,
    Comida,
    Count
}

public class Inventario : MonoBehaviour
{
    private Dictionary<Recursos, int> materialesActuales = new();
    private Dictionary<Recursos, int> materialesMaximos = new();

    public TextMeshProUGUI textoMadera;
    public TextMeshProUGUI textoPiedra;
    public TextMeshProUGUI textoHierro;
    public TextMeshProUGUI textoCarbon;
    public TextMeshProUGUI textoAldeanos;
    public TextMeshProUGUI textoComida;
    public GameObject aldeanoPrefab;
    void Awake()
    {
        for (int i = 0; i < (int)Recursos.Count; i++)
        {
            Recursos recurso = (Recursos)i;
            materialesActuales[recurso] = 0;
            materialesMaximos[recurso] = 0;
        }

        ActualizarTextosRecursos();
    }

    void OnEnable()
    {
        TiempoJuego.eventoDiario += GenerateAldeanos;
    }

    void OnDisable()
    {
        TiempoJuego.eventoDiario -= GenerateAldeanos;
    }

    void ActualizarTextosRecursos()
    {
        textoMadera.text = materialesActuales.GetValueOrDefault(Recursos.Madera) + "/" + materialesMaximos.GetValueOrDefault(Recursos.Madera);
        textoPiedra.text = materialesActuales.GetValueOrDefault(Recursos.Piedra) + "/" + materialesMaximos.GetValueOrDefault(Recursos.Piedra);
        textoHierro.text = materialesActuales.GetValueOrDefault(Recursos.Hierro) + "/" + materialesMaximos.GetValueOrDefault(Recursos.Hierro);
        textoCarbon.text = materialesActuales.GetValueOrDefault(Recursos.Carbon) + "/" + materialesMaximos.GetValueOrDefault(Recursos.Carbon);
        textoAldeanos.text = materialesActuales.GetValueOrDefault(Recursos.Aldeanos) + "/" + materialesMaximos.GetValueOrDefault(Recursos.Aldeanos);
        textoComida.text = materialesActuales.GetValueOrDefault(Recursos.Comida) + "/" + materialesMaximos.GetValueOrDefault(Recursos.Comida);
    }

    public void AddRecursos(Recursos recurso, int cantidad)
    {
        if (!materialesActuales.ContainsKey(recurso) || !materialesMaximos.ContainsKey(recurso))
        {
            Debug.LogWarning($"[INVENTARIO] No contiene la clave para: {recurso}");
            return;
        }

        int valorAntes = materialesActuales[recurso];
        int nuevoValor = Mathf.Min(valorAntes + cantidad, materialesMaximos[recurso]);
        materialesActuales[recurso] = nuevoValor;

        Debug.Log($"[INVENTARIO] Recurso: {recurso} | Antes: {valorAntes} → Después: {nuevoValor} (Agregado: {cantidad})");
        ActualizarTextosRecursos();
    }

    public bool RemoveRecursos(Recursos recurso, int cantidad)
    {
        if (!materialesActuales.ContainsKey(recurso))
            return false;

        if (materialesActuales[recurso] < cantidad)
            return false;

        materialesActuales[recurso] -= cantidad;
        ActualizarTextosRecursos();
        return true;
    }

    public bool RemoveRecursosLote(Dictionary<Recursos, int> recursosARemover)
    {
        foreach (var par in recursosARemover)
        {
            Recursos recurso = par.Key;
            int cantidad = par.Value;

            if (!materialesActuales.ContainsKey(recurso))
            {
                Debug.LogWarning($"[INVENTARIO] No contiene el recurso: {recurso}");
                return false;
            }

            if (materialesActuales[recurso] < cantidad)
            {
                Debug.LogWarning($"[INVENTARIO] No hay suficiente {recurso}. Tiene {materialesActuales[recurso]}, necesita {cantidad}");
                return false;
            }
        }

        foreach (var par in recursosARemover)
        {
            materialesActuales[par.Key] -= par.Value;
        }

        ActualizarTextosRecursos();
        return true;
    }

    public void AddMaxRecursos(Recursos recurso, int cantidad)
    {
        materialesMaximos[recurso] += cantidad;
        ActualizarTextosRecursos();
    }

    public void RemoveMaxRecursos(Recursos recurso, int cantidad)
    {
        materialesMaximos[recurso] -= cantidad;
        ActualizarTextosRecursos();
    }

    public void GenerateAldeanos()
    {
        int espaciosDisponible = materialesMaximos[Recursos.Aldeanos] - materialesActuales[Recursos.Aldeanos];
        if (espaciosDisponible <= 0)
            return;

        int nuevosAldeanos = Mathf.Min(UnityEngine.Random.Range(0, 4), espaciosDisponible);
        for (var i = 0; i < nuevosAldeanos; i++)
        {
            Vector3 posicionAyuntamiento = GestorEstructuras.Instancia.todosLosAyuntamientos[0].transform.position;
            Instantiate(aldeanoPrefab, posicionAyuntamiento + new Vector3(0, -0.5f, 0), Quaternion.identity);
        }
        materialesActuales[Recursos.Aldeanos] += nuevosAldeanos;
        ActualizarTextosRecursos();
    }

    public void ReducirRecursosAMitad()
    {
        foreach (Recursos recurso in Enum.GetValues(typeof(Recursos)))
        {
            if (recurso == Recursos.Count) continue; // Saltamos el enum Count si lo usas solo como límite

            if (materialesActuales.ContainsKey(recurso))
            {
                int cantidadActual = materialesActuales[recurso];
                int cantidadReducida = Mathf.FloorToInt(cantidadActual / 2f);
                materialesActuales[recurso] = cantidadReducida;

                Debug.Log($"[INVENTARIO] Se ha reducido {recurso} a la mitad. Nuevo valor: {cantidadReducida}");
            }
        }

        ActualizarTextosRecursos();
    }
}