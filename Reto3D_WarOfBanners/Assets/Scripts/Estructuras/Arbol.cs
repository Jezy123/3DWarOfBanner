using UnityEngine;
using System.Collections;
using System.Collections.Generic;
namespace Estructuras
{
    public class Arbol : Estructura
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
        private bool siendoDestruido = false;

        public override void Destruir()
        {
            if (!siendoDestruido)
            {
                siendoDestruido = true;
                StartCoroutine(AnimarCaidaYDestruir());
            }
        }

        IEnumerator AnimarCaidaYDestruir()
        {
            Quaternion rotacionInicial = transform.rotation;
            Quaternion rotacionFinal = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, 90f);

            float duracion = 0.5f;
            float tiempo = 0f;

            while (tiempo < duracion)
            {
                transform.rotation = Quaternion.Slerp(rotacionInicial, rotacionFinal, tiempo / duracion);
                tiempo += Time.deltaTime;
                yield return null;
            }

            transform.rotation = rotacionFinal;

            inventario.AddRecursos(Recursos.Madera, 15);

            Destroy(gameObject);
        }
    }
}
