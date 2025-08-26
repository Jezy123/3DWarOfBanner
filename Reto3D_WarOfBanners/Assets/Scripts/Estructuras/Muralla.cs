using UnityEngine;

namespace Estructuras 
{
    public class Murallas : Estructura
    {
        public GameObject modeloIndividual;
        public GameObject modeloRecto;
        public GameObject modeloT;
        public GameObject modeloCruz;
        public GameObject modeloFinal;
        public GameObject modeloL;
        void Awake()
        {
            tamano = new Vector2Int(1, 1); // Se ejecuta antes de Start
        }
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

            GestorEstructuras.Instancia.todasLasMurallas.Add(this);
            GestorEstructuras.Instancia.ActualizarListaGeneral();
            tamano = new Vector2Int(1, 1);
            enConstruccion = true;
            tiempoConstruccion = 0;
            vida = 200f;
            ataca = false;
            trabajadores = 0;
            nivel = 1;
            
            foreach (Transform child in GetComponentsInChildren<Transform>())
            {
                switch (child.name)
                {
                    case "MurallaFinal":
                        modeloFinal = child.gameObject;
                        break;
                    case "MurallaIndividual":
                        modeloIndividual = child.gameObject;
                        break;
                    case "MurallaT":
                        modeloT = child.gameObject;
                        break;
                    case "MurallaCruz":
                        modeloCruz = child.gameObject;
                        break;
                    case "MurallaRecta":
                        modeloRecto = child.gameObject;
                        break;
                    case "MurallaL":
                        modeloL = child.gameObject;
                        break;
                }
            }

            ActualizarModeloVisual(true);
        }

        public void ActualizarModeloVisual(bool actualizarVecinos = true)
        {
            // Desactivar todos los modelos
            modeloRecto.SetActive(false);
            modeloL.SetActive(false);
            modeloT.SetActive(false);
            modeloCruz.SetActive(false);
            modeloIndividual.SetActive(false);
            modeloFinal.SetActive(false);

            // Detectar conexiones
            Murallas norte = BuscarMurallaEn(Vector3.forward);
            Murallas sur = BuscarMurallaEn(Vector3.back);
            Murallas este = BuscarMurallaEn(Vector3.right);
            Murallas oeste = BuscarMurallaEn(Vector3.left);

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
                    modeloT.transform.rotation = Quaternion.Euler(0, 0, 0);
                    modeloT.transform.localPosition = new Vector3(0, -0f, -0.12f);

                }
                else if (!sur)
                {
                    modeloT.transform.rotation = Quaternion.Euler(0, 180, 0);
                    modeloT.transform.localPosition = new Vector3(0, -0f, 0.105f);
                }
                else if (!este)
                {
                    modeloT.transform.rotation = Quaternion.Euler(0, 90, 0);
                    modeloT.transform.localPosition = new Vector3(-0.1f, -0f, 0);
                }
                else if (!oeste)
                {
                    modeloT.transform.rotation = Quaternion.Euler(0, 270, 0);
                    modeloT.transform.localPosition = new Vector3(0.12f, -0f, 0);

                }
            }
            else if (totalConexiones == 2)
            {
                if ((norte && sur) || (este && oeste))
                {
                    modeloRecto.SetActive(true);
                    modeloRecto.transform.rotation =
                        (norte && sur) ? Quaternion.Euler(0, 0, 0) : Quaternion.Euler(0, 90, 0);
                }
                else
                {
                    modeloL.SetActive(true);

                    if (norte && este)
                    {
                        modeloL.transform.rotation = Quaternion.Euler(0, 180, 0);
                        modeloL.transform.localPosition = new Vector3(0, -0f, 0.11f);
                    }
                    else if (este && sur)
                    {
                        modeloL.transform.rotation = Quaternion.Euler(0, 270, 0);
                        modeloL.transform.localPosition = new Vector3(0.11f, -0f, -0.0f);
                    }
                    else if (sur && oeste)
                    {
                        modeloL.transform.rotation = Quaternion.Euler(0, 0, 0);
                        modeloL.transform.localPosition = new Vector3(0, -0f, -0.11f);

                    }
                    else if (oeste && norte)
                    {
                        modeloL.transform.rotation = Quaternion.Euler(0, 90, 0);
                        modeloL.transform.localPosition = new Vector3(-0.116f, -0f, 0.002f);


                    }
                }
            }
            else if (totalConexiones == 1)
            {
                modeloFinal.SetActive(true);
                if (norte)
                {
                    modeloFinal.transform.rotation = Quaternion.Euler(0, 0, 0);
                    modeloFinal.transform.localPosition = new Vector3(0, -0f, 0.195f);

                }
                else if(sur)
                {
                    modeloFinal.transform.rotation = Quaternion.Euler(0, -180, 0);
                    modeloFinal.transform.localPosition = new Vector3(0, -0f, -0.195f);

                }  else if(este)
                {
                    modeloFinal.transform.rotation = Quaternion.Euler(0, 90, 0);
                    modeloFinal.transform.localPosition = new Vector3(0.195f, -0f, 0);
                }
                else if(oeste)
                {
                    modeloFinal.transform.rotation = Quaternion.Euler(0, -90, 0);
                    modeloFinal.transform.localPosition = new Vector3(-0.195f, -0f, 0);

                }
            }
            else
            {
                modeloIndividual.SetActive(true);
                modeloIndividual.transform.rotation = Quaternion.Euler(0, 0, 0);
            }
        }
        public Murallas BuscarMurallaEn(Vector3 direccion)
        {
            Vector3 destino = transform.position + direccion;

            foreach (Murallas muralla in GestorEstructuras.Instancia.todasLasMurallas)
            {
                if (muralla == null || muralla.gameObject == null)
                    continue;

                if (muralla != this && Vector3.Distance(muralla.transform.position, destino) < 0.8f)
                {
                    return muralla;
                }
            }
            return null;
        }

        // Update is called once per frame
        void Update()
        {
            
        }

        public override void Destruir()
        {
            // Aqu� va toda tu l�gica previa a destruir
            Debug.Log("Estructura destruida: " + gameObject.name);
           
            // Ejemplo: soltar recursos
            Destroy(gameObject);
        }
        void OnDestroy()
        {
            GestorEstructuras.Instancia.todasLasMurallas.Remove(this);
            ActualizarModeloVisual(true);
            GestorEstructuras.Instancia.ActualizarListaGeneral();
        }
    }  
}
