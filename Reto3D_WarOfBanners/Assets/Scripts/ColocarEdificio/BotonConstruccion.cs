using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class BotonConstruccion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public CosteConstruccionSO costeConstruccionSO; // Asignar en el Inspector
    public GameObject panelCostePrefab; // Panel flotante donde se mostrarán los recursos
    public Transform contenidoPanel; // El objeto hijo llamado "Contenido"
    public GameObject recursoFilaPrefab; // Prefab con icono + texto (RecursoFilaPrefab)

    private GameObject panelInstanciado;

    public void OnPointerEnter(PointerEventData eventData)
    {
        MostrarCoste();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OcultarCoste();
    }

    private void MostrarCoste()
    {
        if (panelCostePrefab == null || recursoFilaPrefab == null || costeConstruccionSO == null)
        {
            Debug.LogWarning("Faltan referencias en BotonConstruccion.");
            return;
        }

        // Activar el panel (o instanciar si lo prefieres)
        panelCostePrefab.SetActive(true);

        // Eliminar hijos anteriores del contenido
        foreach (Transform hijo in contenidoPanel)
        {
            Destroy(hijo.gameObject);
        }

        // Por cada recurso del coste, instanciar una fila
        foreach (var entrada in costeConstruccionSO.recursos)
        {
            GameObject fila = Instantiate(recursoFilaPrefab, contenidoPanel);

            // Cambiar imagen del icono
            Image icono = fila.transform.Find("Icono").GetComponent<Image>();
            Sprite sprite = Resources.Load<Sprite>("Icons/" + entrada.tipo.ToString());
            if (sprite != null)
                icono.sprite = sprite;

            // Cambiar texto con cantidad
            TextMeshProUGUI texto = fila.transform.Find("CantidadTexto").GetComponent<TextMeshProUGUI>();
            texto.text = entrada.cantidad.ToString();
        }

        // Puedes mover el panel a la posición del ratón si quieres
        panelCostePrefab.transform.position = Input.mousePosition;
    }

    private void OcultarCoste()
    {
        if (panelCostePrefab != null)
            panelCostePrefab.SetActive(false);
    }
}