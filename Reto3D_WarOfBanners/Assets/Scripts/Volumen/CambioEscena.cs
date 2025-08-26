using UnityEngine;
using UnityEngine.SceneManagement;

public class CamioEscena : MonoBehaviour
{
public void VolverAlMenu()
{
    Time.timeScale = 1f; // Asegura que el tiempo está activo
    SceneManager.LoadScene("scene");
}

}
