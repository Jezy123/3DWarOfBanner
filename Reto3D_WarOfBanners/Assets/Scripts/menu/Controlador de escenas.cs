using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class Controladordeescenas : MonoBehaviour
{
    public Slider sizeSlider;

    public void CargarEscenaJuego()
    {
        VariablesGlobales.tamanoMapa = Mathf.RoundToInt(sizeSlider.value);
        SceneManager.LoadScene("Scene");
    }

     public void CargarEscenaMenu()
    {
        SceneManager.LoadScene("MenuInicio");
    }


    public void SalirDelJuego()
    {
        Application.Quit();
    }

     void Start()
    {
        // Nos aseguramos de escuchar cuando se cargue cualquier escena
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void CargarEscenaVol()
    {
        SceneManager.LoadScene("Volumen");
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Volumen")
        {
            GameObject canvas = GameObject.Find("CanvasMenu");
            if (canvas != null)
            {
                canvas.SetActive(true);
            }
        }
    }

    void OnDestroy()
    {
        // Importante: quitar el evento cuando se destruye el objeto
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}

