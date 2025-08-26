using UnityEngine;
using UnityEngine.UI;

/*public class OpcionesPersistentes : MonoBehaviour
{
    public Image brilloOverlay; // Asignar desde el Inspector
    public AudioSource musicaFondo;


    private static OpcionesPersistentes instancia;

    private const float ALPHA_MAXIMO = 233f / 255f;

    private void Awake()
    {
        // Evitar duplicados si ya hay una instancia
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        AplicarConfiguraciones();

        if (musicaFondo != null && !musicaFondo.isPlaying)
{
    musicaFondo.loop = true;
    musicaFondo.volume = AudioListener.volume;
    musicaFondo.Play();
}
 
    }

    private void AplicarConfiguraciones()
    {
        AplicarVolumen();
        AplicarBrillo();
    }

    public void AplicarVolumen()
    {
        float volumen = PlayerPrefs.GetFloat("volumen", 1f);
        AudioListener.volume = volumen;
    }

    public void AplicarBrillo()
    {
        if (brilloOverlay == null) return;

        float brillo = PlayerPrefs.GetFloat("brillo", 1f);
        float alpha = (1f - brillo) * ALPHA_MAXIMO;

        Color color = brilloOverlay.color;
        color.a = alpha;
        brilloOverlay.color = color;
    }
}*/

using UnityEngine;
using UnityEngine.UI;

public class OpcionesPersistentes : MonoBehaviour
{
    public Image brilloOverlay; // Si lo asignas en el Inspector, bien. Si no, lo busca.
    public string nombreBrilloOverlay = "BrilloOverlay"; // Debe coincidir con el nombre del GameObject

    private static OpcionesPersistentes instancia;

    private const float ALPHA_MAXIMO = 233f / 255f;

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        Invoke(nameof(AplicarConfiguraciones), 0.1f); // Esperamos un frame por si la UI tarda en cargar
    }

    private void AplicarConfiguraciones()
    {
        AplicarVolumen();
        AplicarBrillo();
    }

    public void AplicarVolumen()
    {
        float volumen = PlayerPrefs.GetFloat("volumen", 1f);
        AudioListener.volume = volumen;
    }

    public void AplicarBrillo()
    {
        // Buscar dinámicamente si no está asignado
        BuscarOBuscarBrilloOverlay();

        if (brilloOverlay == null)
        {
            Debug.LogWarning("No se encontró BrilloOverlay. No se aplicará brillo.");
            return;
        }

        float brillo = PlayerPrefs.GetFloat("brillo", 1f);
        float alpha = (1f - brillo) * ALPHA_MAXIMO;

        Color color = brilloOverlay.color;
        color.a = alpha;
        brilloOverlay.color = color;
    }

    private void BuscarOBuscarBrilloOverlay()
    {
        if (brilloOverlay != null) return;

        GameObject obj = GameObject.Find(nombreBrilloOverlay);
        if (obj != null)
        {
            brilloOverlay = obj.GetComponent<Image>();
            Debug.Log($"BrilloOverlay asignado dinámicamente: {obj.name}");
        }
        else
        {
            Debug.LogWarning($"No se encontró GameObject con nombre '{nombreBrilloOverlay}'");
        }
    }
}

