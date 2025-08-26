using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderSize : MonoBehaviour
{
    public Slider sizeSlider;
    public TextMeshProUGUI valueText;

    void Start()
    {
        // Mostrar el valor inicial del slider
        UpdateText(sizeSlider.value);

        // Escuchar cuando el slider cambie de valor
        sizeSlider.onValueChanged.AddListener(UpdateText);
    }

    // Estas funciones se llaman desde los botones en el Editor
    public void SetSmallSize()
    {
        sizeSlider.value = 80; // Tamaño pequeño
    }

    public void SetMediumSize()
    {
        sizeSlider.value = 120; // Tamaño mediano
    }

    public void SetLargeSize()
    {
        sizeSlider.value = 160; // Tamaño grande
    }
    public void UpdateText(float value)
    {
        valueText.text = value.ToString("0"); // Muestra sin decimales
    }

}