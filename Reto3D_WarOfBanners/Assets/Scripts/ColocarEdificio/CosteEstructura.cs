using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NuevoCoste", menuName = "Construccion/CosteEstructura")]
public class CosteEstructura : ScriptableObject
{
    [System.Serializable]
    public struct Entrada
    {
        public Recursos tipo;
        public int cantidad;
    }

    public List<Entrada> recursos;
}