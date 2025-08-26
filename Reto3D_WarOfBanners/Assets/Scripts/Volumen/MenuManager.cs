/*using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject canvasMenu;

    
    public void AbrirMenu()
    {
        canvasMenu.SetActive(true);
        Time.timeScale = 0f; 
    }

    
    public void CerrarMenu()
    {
        canvasMenu.SetActive(false);
        Time.timeScale = 1f; 
    }
}*/

using UnityEngine;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    public GameObject canvasMenu;
    private CanvasGroup canvasGroup;

    private void Start()
    {
        canvasGroup = canvasMenu.GetComponent<CanvasGroup>();
        canvasMenu.SetActive(false);
    }

    public void AbrirMenu()
    {
        canvasMenu.SetActive(true);
        StartCoroutine(FadeCanvas(canvasGroup, 0f, 1f, 0.3f));
        Time.timeScale = 0f;
    }

    public void CerrarMenu()
    {
        StartCoroutine(FadeCanvas(canvasGroup, 1f, 0f, 0.3f, () => {
            canvasMenu.SetActive(false);
        }));
        Time.timeScale = 1f;
    }

    IEnumerator FadeCanvas(CanvasGroup group, float from, float to, float duration, System.Action onComplete = null)
    {
        float elapsed = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // Funciona incluso si Time.timeScale = 0
            float alpha = Mathf.Lerp(from, to, elapsed / duration);
            group.alpha = alpha;
            yield return null;
        }

        group.alpha = to;
        group.interactable = to > 0.9f;
        group.blocksRaycasts = to > 0.9f;

        onComplete?.Invoke();
    }
}

