using UnityEngine;

namespace Estructuras
{
    public class Piedra2x2 : Estructura
    {
        void Awake()
        {
            tamano = new Vector2Int(2, 2); // Se ejecuta antes de Start
        }
        void Start()
        {
            enConstruccion = false;
            tiempoConstruccion = 0;
            vida = 10f;
            ataca = false;
            trabajadores = 0;
            nivel = 1;
        }
    }
}
