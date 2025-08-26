using UnityEngine;

namespace Estructuras
{
    public class Cuartel : Estructura
    {
        void Start()
        {
            enConstruccion = true;
            tiempoConstruccion = 0;
            vida = 0f;
            ataca = false;
            trabajadores = 0;
            nivel = 1;
        }
    }
}
