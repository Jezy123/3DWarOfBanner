using System.Linq;
using UnityEngine;

namespace Estructuras
{
    public class Lechugas : Estructura
    {
        public Inventario inventario;
        void Start()
        {
            inventario = FindObjectOfType<Inventario>();
            GestorEstructuras.Instancia.todasLasLechugas.Add(this);
            enConstruccion = true;
        
            vida = 0f;
            ataca = false;
            trabajadoresMaximos = 4;
            trabajadores = 4;
            nivel = 1;
            diasParaConstruir = 3;
            diasConstruccionRestantes = diasParaConstruir;
            
            TiempoJuego.eventoDiario += ProcesoConstruccion;
            TiempoJuego.eventoCadaDosDias += Generate;

        }
        
        


        void OnDisable()
        {
            // Desuscripción para evitar errores si se destruye el objeto
            TiempoJuego.eventoCadaDosDias -= Generate;
        }

        void Generate() {
            if (!enConstruccion) {
                if (EstaCercaDeCamino())
                {
                    if (trabajadores > 0)
                    {
                        inventario.AddRecursos(Recursos.Comida, 1 * trabajadores);
                    }
                    else
                    {
                        Debug.Log("No hay trabajadores suficientes");
                    }
                }
               
            }
           
           
        }

    }
}
