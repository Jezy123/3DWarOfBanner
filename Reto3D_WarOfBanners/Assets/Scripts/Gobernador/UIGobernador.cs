using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class UIGobernador : MonoBehaviour
{
    [SerializeField] private GameObject panelPeticion;
    [SerializeField] private TextMeshProUGUI textoPeticion;
    [SerializeField] private TextMeshProUGUI textoError;

    [SerializeField] private TextMeshProUGUI textoDiasRestantes;

    [SerializeField] private Button botonCompletar;

    private Gobernador gobernador;

    [SerializeField] private GameObject pergaminoAbiertoGO;
    [SerializeField] private GameObject pergaminoCerradoGO;
    [SerializeField] private Button botonTogglePergamino;

    [SerializeField] private RectTransform botonToggleRect;
    [SerializeField] private Vector2 posicionAbierto = new Vector2(702, 131);
    [SerializeField] private Vector2 posicionCerrado = new Vector2(720, 504);


    private bool pergaminoAbierto = true;

    void Start()
    {
        gobernador = FindObjectOfType<Gobernador>();

        if (gobernador == null)
        {
            Debug.LogError("No se encontró el Gobernador en la escena.");
        }

        botonCompletar.onClick.AddListener(CompletarPeticion);
        ActualizarUI();
    }

    public void TogglePergamino()
    {
        pergaminoAbierto = !pergaminoAbierto;

        if (botonToggleRect != null)
        {
            botonToggleRect.anchoredPosition = pergaminoAbierto ? posicionAbierto : posicionCerrado;
        }
        else
        {
            Debug.LogWarning("RectTransform del botón toggle no asignado.");
        }

        ActualizarUI();
    }

    public void ActualizarUI()
    {
        if (gobernador == null)
        {
            Debug.LogWarning("Gobernador no encontrado al intentar actualizar UI.");
            return;
        }

        bool hayPeticion = gobernador.HayPeticionActiva();

        panelPeticion.SetActive(hayPeticion); // ← ¡esto oculta el panel entero si no hay petición!

        pergaminoAbiertoGO.SetActive(hayPeticion && pergaminoAbierto);
        pergaminoCerradoGO.SetActive(hayPeticion && !pergaminoAbierto);

        if (hayPeticion)
        {
            textoDiasRestantes.text = gobernador.GetDiasRestantesPeticion() + "d restantes";
            textoDiasRestantes.gameObject.SetActive(true);

            if (pergaminoAbierto)
            {
                textoPeticion.text = gobernador.GetDescripcionPeticionActual();
                botonCompletar.gameObject.SetActive(true);
            }
            else
            {
                textoPeticion.text = "";
                botonCompletar.gameObject.SetActive(false);
            }
        }
        else
        {
            textoPeticion.text = "";
            textoDiasRestantes.text = "";
            textoDiasRestantes.gameObject.SetActive(false);
            botonCompletar.gameObject.SetActive(false);
        }
    }

    public void CompletarPeticion()
    {
        bool completada = gobernador.CompletarPeticionActual();

        if (completada)
        {
            textoError.text = "";
            ActualizarUI();
        }
        else
        {
            textoError.text = "No tienes los recursos necesarios.";
            StartCoroutine(LimpiarTextoError());
        }
    }

    public void PeticionExpiradaMensaje() {
        textoError.text = "La peticion ha expirado.";
        textoPeticion.text = "";
        StartCoroutine(LimpiarTextoError());

    }

    private IEnumerator LimpiarTextoError()
    {
        yield return new WaitForSeconds(4f);
        textoError.text = "";
        ActualizarUI();
    }
}
