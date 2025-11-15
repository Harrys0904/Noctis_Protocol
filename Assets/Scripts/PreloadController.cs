using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;   // <-- WAJIB kalau pakai TMP
using System.Collections;


public class PreloadController : MonoBehaviour
{
    public CanvasGroup loadingPanel;
    public CanvasGroup logoPanel;
    public TextMeshProUGUI loadingText;


    public float logoStayTime = 2f;        // Lama logo muncul
    public float fadeDuration = 1.2f;      // Fade in/out
    public int nextSceneIndex = 1;         // MainMenu

    void Start()
    {
        StartCoroutine(PreloadSequence());
    }

    IEnumerator PreloadSequence()
    {
        // 1. Sembunyikan dulu
        loadingPanel.alpha = 0;
        logoPanel.alpha = 0;

        loadingPanel.gameObject.SetActive(true);
        logoPanel.gameObject.SetActive(true);

        // 2. Fade-in logo
        yield return StartCoroutine(FadeCanvasGroup(logoPanel, 0, 1, fadeDuration));

        // 3. Diam selama logoStayTime
        yield return new WaitForSeconds(logoStayTime);

        // 4. Fade-out logo
        yield return StartCoroutine(FadeCanvasGroup(logoPanel, 1, 0, fadeDuration));

        // 5. Fade-in loading panel
        yield return StartCoroutine(FadeCanvasGroup(loadingPanel, 0, 1, fadeDuration));

        // 6. Simulasi loading progression
        float fakeLoad = 0f;

        while (fakeLoad < 1f)
        {
            fakeLoad += Time.deltaTime * 0.4f; // KECEPATAN LOADING
            loadingText.text = "Loading... " + Mathf.RoundToInt(fakeLoad * 100) + "%";
            yield return null;
        }

        // 7. Load Main Menu
        SceneManager.LoadScene(nextSceneIndex);
    }

    IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }

        cg.alpha = to;
    }
}
