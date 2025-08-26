using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Estructuras
{
    public class TorreArc : Estructura
    {
        public float radioDeteccion = 5f;
        public float tiempoEntreAtaques = 1.5f;

        private float tiempoUltimoAtaque;
        public  List<Enemigo> enemigosEnRango = new();
        public GameObject flechaPrefab;
        public Transform puntoDisparo;
        

        void Start()
        {
            GestorEstructuras.Instancia.todasLasTorresArc.Add(this);

            enConstruccion = true;
            tiempoConstruccion = 5;
            diasConstruccionRestantes = diasParaConstruir;
            vida = 100f;
            ataca = true;

            trabajadoresMaximos = 1;
            trabajadores = 0;
            nivel = 1;
            
            TiempoJuego.eventoDiario += ProcesoConstruccion;
        }

        void Update()
        {
            if (Time.time - tiempoUltimoAtaque < tiempoEntreAtaques) return;
            if (enConstruccion == true || trabajadores == 0) return;

            tiempoUltimoAtaque = Time.time;
            Atacar();
        }

        void OnTriggerEnter(Collider other)
        {
            Enemigo e = other.GetComponent<Enemigo>();
  
            if (e != null && !enemigosEnRango.Contains(e))
                enemigosEnRango.Add(e);
        }

        void OnTriggerExit(Collider other)
        {
            Enemigo e = other.GetComponent<Enemigo>();
            if (e != null)
                enemigosEnRango.Remove(e);
        }

        void Atacar()
        {
            enemigosEnRango.RemoveAll(e => e == null || e.vida <= 0);
            if (enemigosEnRango.Count == 0) return;
            GameObject flechaGO = Instantiate(flechaPrefab, puntoDisparo.position, Quaternion.identity);
            Enemigo objetivo = enemigosEnRango[0];
            FlechaVisual flecha = flechaGO.GetComponent<FlechaVisual>();
            if (flecha != null)
            {
                flecha.Inicializar(objetivo.transform);
            }

            StartCoroutine(AplicarDañoDespuesDeRetraso(objetivo, 0.2f));
        }

        IEnumerator AplicarDañoDespuesDeRetraso(Enemigo objetivo, float delay)
        {
            Debug.Log("Entra a hacer daño");
            yield return new WaitForSeconds(delay);

            if (objetivo != null)
            {
                objetivo.vida -= daño;
                if (objetivo.vida <= 0)
                {
                    Destroy(objetivo.gameObject);
                }
            }
        }
    }
}