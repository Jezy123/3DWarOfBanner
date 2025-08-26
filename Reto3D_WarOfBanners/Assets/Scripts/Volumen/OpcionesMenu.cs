/*using UnityEngine;
using UnityEngine.UI;

public class OpcionesMenu : MonoBehaviour
{
    [Header("Sliders")]
    public Slider sliderVolumen;
    public Slider sliderBrillo;

    [Header("Brillo")]
    public Image brilloOverlay; // Imagen negra encima del canvas

    private float volumenActual;
    private float brilloActual;

    // Constante para el alpha máximo (233 / 255 ≈ 0.9137)
    private const float ALPHA_MAXIMO = 233f / 255f;

    private void Start()
    {
        // Cargar valores guardados o usar por defecto
        volumenActual = PlayerPrefs.GetFloat("volumen", 1f);
        brilloActual = PlayerPrefs.GetFloat("brillo", 1f);

        sliderVolumen.value = volumenActual;
        sliderBrillo.value = brilloActual;

        CambiarVolumen(volumenActual);
        CambiarBrillo(brilloActual);

        sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
        sliderBrillo.onValueChanged.AddListener(CambiarBrillo);
    }

    public void CambiarVolumen(float valor)
    {
        volumenActual = valor;
        AudioListener.volume = volumenActual;
        PlayerPrefs.SetFloat("volumen", volumenActual);
    }

    public void CambiarBrillo(float valor)
    {
        brilloActual = valor;

        // Calculamos el alpha final (0 a 0.9137)
        float alpha = (1f - brilloActual) * ALPHA_MAXIMO;

        // Aplicamos el alpha a la imagen negra
        Color color = brilloOverlay.color;
        color.a = alpha;
        brilloOverlay.color = color;

        PlayerPrefs.SetFloat("brillo", brilloActual);
    }

    public void RestablecerOpciones()
{
    sliderVolumen.value = 1f; // Esto llama automáticamente a CambiarVolumen por el listener
    sliderBrillo.value = 1f;  // Esto llama automáticamente a CambiarBrillo

    PlayerPrefs.SetFloat("volumen", 1f);
    PlayerPrefs.SetFloat("brillo", 1f);
    PlayerPrefs.Save();
}

}*/




  ///////////////////////////////////////
using UnityEngine;
using UnityEngine.UI;

public class OpcionesMenu : MonoBehaviour
{
    public Slider sliderVolumen;
    public Slider sliderBrillo;

    public Image brilloOverlay;
    public string nombreBrilloOverlay = "BrilloOverlay"; // Pon el nombre real aquí

    private float volumenActual;
    private float brilloActual;
    private const float ALPHA_MAXIMO = 233f / 255f;

    private void Start()
    {
        AsignarBrilloOverlay();

        volumenActual = PlayerPrefs.GetFloat("volumen", 1f);
        brilloActual = PlayerPrefs.GetFloat("brillo", 1f);

        sliderVolumen.value = volumenActual;
        sliderBrillo.value = brilloActual;

        sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
        sliderBrillo.onValueChanged.AddListener(CambiarBrillo);

        // Aplicar valores guardados
        CambiarVolumen(volumenActual);
        CambiarBrillo(brilloActual);
    }

    // Método para buscar la imagen de brillo en escena (o en hijos)
    void AsignarBrilloOverlay()
    {
        if (brilloOverlay == null)
        {
            // Intenta buscar por nombre en toda la escena
            GameObject obj = GameObject.Find(nombreBrilloOverlay);
            if (obj != null)
            {
                brilloOverlay = obj.GetComponent<Image>();
                Debug.Log($"brilloOverlay asignado dinámicamente: {obj.name}");
            }
            else
            {
                Debug.LogWarning($"No se encontró GameObject con nombre '{nombreBrilloOverlay}' para brilloOverlay");
            }
        }
    }

    public void CambiarVolumen(float valor)
    {
        volumenActual = valor;
        AudioListener.volume = volumenActual;
        PlayerPrefs.SetFloat("volumen", volumenActual);
    }

    public void CambiarBrillo(float valor)
    {
        brilloActual = valor;

        // Cada vez que cambie brillo, aseguramos que la referencia es válida
        if (brilloOverlay == null)
        {
            AsignarBrilloOverlay();

            // Si sigue sin asignar, no hacer nada para evitar errores
            if (brilloOverlay == null)
            {
                Debug.LogWarning("brilloOverlay sigue sin asignarse. Brillo no se aplicará.");
                return;
            }
        }

        float alpha = (1f - brilloActual) * ALPHA_MAXIMO;
        Color color = brilloOverlay.color;
        color.a = alpha;
        brilloOverlay.color = color;

        PlayerPrefs.SetFloat("brillo", brilloActual);
    }

    public void RestablecerOpciones()
    {
        sliderVolumen.value = 1f;
        sliderBrillo.value = 1f;

        PlayerPrefs.SetFloat("volumen", 1f);
        PlayerPrefs.SetFloat("brillo", 1f);
        PlayerPrefs.Save();
    }
}
