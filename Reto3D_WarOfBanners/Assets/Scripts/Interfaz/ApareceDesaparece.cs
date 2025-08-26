using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject activo;
    public Button btnConstruir;

    public AudioSource audioSource; // ← Aquí agregas el componente de sonido
    public AudioClip sonidoActivar;
    

    public void Activar()
    {
        activo.SetActive(true);
        btnConstruir.gameObject.SetActive(false);

        if (audioSource != null && sonidoActivar != null)
        {
            audioSource.PlayOneShot(sonidoActivar);
        }
    }

    public void Desactivar()
    {
        activo.SetActive(false);
        btnConstruir.gameObject.SetActive(true);
    }
}