using UnityEngine;

namespace Estructuras
{
    public class Piedra : Estructura
    {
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
