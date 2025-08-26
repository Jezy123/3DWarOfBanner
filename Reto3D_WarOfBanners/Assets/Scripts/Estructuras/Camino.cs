using UnityEngine;

namespace Estructuras
{
    public class Camino : Estructura
    {
        public bool conectado = false;
        public GameObject modeloRecto;
        public GameObject modeloCurva;
        public GameObject modeloT;
        public GameObject modeloCruz;
        public NavMeshRebuilder navMesh;

        void Awake()
        {
            navMesh = FindFirstObjectByType<NavMeshRebuilder>();
        }
        void Start()
        {
            GestorEstructuras.Instancia.todasLosCaminos.Add(this); 
            enConstruccion = false;
            tiempoConstruccion = 0;
            vida = 10f;
            ataca = false;
            trabajadores = 0;
            nivel = 1;
            GestorCaminos.Instancia.ValidarConexionesDeTodosLosCaminos();
            foreach (Transform child in GetComponentsInChildren<Transform>())
            {
                switch (child.name)
                {
                    case "modeloRecto":
                        modeloRecto = child.gameObject;
                        break;
                    case "modeloCurva":
                        modeloCurva = child.gameObject;
                        break;
                    case "modeloT":
                        modeloT = child.gameObject;
                        break;
                    case "modeloCruz":
                        modeloCruz = child.gameObject;
                        break;
                }
            }
            navMesh.RebuildNavMeshAsync();
            ActualizarModeloVisual(true);
        }
        void OnDestroy()
        {
            GestorEstructuras.Instancia.todasLosCaminos.Remove(this); 
            ActualizarModeloVisual(true);
            GestorCaminos.Instancia.ValidarConexionesDeTodosLosCaminos();
            navMesh.RebuildNavMeshAsync();
        }

        public void ActualizarModeloVisual(bool actualizarVecinos = true)
        {
            // Desactivar todos los modelos
            modeloRecto.SetActive(false);
            modeloCurva.SetActive(false);
            modeloT.SetActive(false);
            modeloCruz.SetActive(false);


            // Detectar conexiones
            Camino norte = BuscarCaminoEn(Vector3.forward);
            Camino sur = BuscarCaminoEn(Vector3.back);
            Camino este = BuscarCaminoEn(Vector3.right);
            Camino oeste = BuscarCaminoEn(Vector3.left);

            int totalConexiones = 0;
            if (norte != null)
            {
                totalConexiones++;
                if (actualizarVecinos)
                {
                    norte.ActualizarModeloVisual(false);
                }
            }
            if (sur != null)
            {
                totalConexiones++;
                if (actualizarVecinos)
                {
                    sur.ActualizarModeloVisual(false);
                }
            }
            if (este != null)
            {
                totalConexiones++;
                if (actualizarVecinos)
                {
                    este.ActualizarModeloVisual(false);
                }
            }
            if (oeste != null)
            {
                totalConexiones++;
                if (actualizarVecinos)
                {
                    oeste.ActualizarModeloVisual(false);
                }
            }
            Debug.Log(totalConexiones);
            // Determinar modelo y rotación
            if (totalConexiones == 4)
            {
                modeloCruz.SetActive(true);
                modeloCruz.transform.rotation = transform.rotation;
            }
            else if (totalConexiones == 3)
            {
                modeloT.SetActive(true);

                if (!norte)
                {
                    modeloT.transform.rotation = Quaternion.Euler(0, -90, 0);
                    modeloT.transform.localPosition = new Vector3(0, 0, -0.02f);
                }
                else if (!sur)
                     modeloT.transform.rotation = Quaternion.Euler(0, 90, 0);
               
                else if (!este)
                    modeloT.transform.rotation = Quaternion.Euler(0, 0, 0);
                else if (!oeste)
                    modeloT.transform.rotation = Quaternion.Euler(0, 180, 0);
            }
            else if (totalConexiones == 2)
            {
                if ((norte && sur) || (este && oeste))
                {
                    modeloRecto.SetActive(true);
                    modeloRecto.transform.rotation = (norte && sur) ?
                        Quaternion.Euler(0, 90, 0) :
                        Quaternion.Euler(0, 0, 0);
                }
                else
                {
                    modeloCurva.SetActive(true);

                    if (norte && este)
                        modeloCurva.transform.rotation = Quaternion.Euler(0, 90, 0);
                    else if (este && sur)
                        modeloCurva.transform.rotation = Quaternion.Euler(0, 180, 0);
                    else if (sur && oeste)
                        modeloCurva.transform.rotation = Quaternion.Euler(0, -90, 0);
                    else if (oeste && norte)
                        modeloCurva.transform.rotation = Quaternion.Euler(0, 0, 0);
                }
            }
            else if(totalConexiones == 1)
            {
                modeloRecto.SetActive(true);
                if (norte || sur)
                {
                    modeloRecto.transform.rotation = Quaternion.Euler(0, 90, 0);
                }
                else
                {
                    modeloRecto.transform.rotation = Quaternion.Euler(0, 0, 0);
                }
            }
            else
            {
                modeloRecto.SetActive(true);
                modeloRecto.transform.rotation = Quaternion.Euler(0, 0, 0);
            }
        }


        public Camino BuscarCaminoEn(Vector3 direccion)
        {
            Vector3 destino = transform.position + direccion;

            foreach (Camino camino in GestorEstructuras.Instancia.todasLosCaminos)
            {
                if (camino != this && Vector3.Distance(camino.transform.position, destino) < 0.9f)
                {
                    return camino;
                }
            }
            return null;
        }
        


    }
}
