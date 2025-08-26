using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Construccion/Nuevo Coste")]
public class CosteConstruccionSO : ScriptableObject
{
    public List<RecursoCantidad> recursos;
}

[System.Serializable]
public class RecursoCantidad
{
    public Recursos tipo;
    public int cantidad;
}