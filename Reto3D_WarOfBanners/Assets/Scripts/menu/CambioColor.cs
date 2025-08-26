using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class CambioColor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private TextMeshProUGUI texto;
    public Color colorNormal = Color.white;
    public Color colorResaltado = Color.yellow;

    void Awake()
    {
        // Busca automáticamente el componente TextMeshProUGUI hijo
        texto = GetComponentInChildren<TextMeshProUGUI>();

        // Guarda el color original si no se ha configurado manualmente
        if (texto != null)
        {
            colorNormal = texto.color;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (texto != null)
            texto.color = colorResaltado;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (texto != null)
            texto.color = colorNormal;
    }
}
