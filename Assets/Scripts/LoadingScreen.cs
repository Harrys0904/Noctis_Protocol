using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    public Slider loadingBar;
    public TextMeshProUGUI percentageText;
    public FadeController fadeController;

    public float minimumLoadTime = 3f; // Durasi minimal tampil loading screen
    private float timer = 0f;

    void Start()
    {
        StartCoroutine(LoadLevelAsync());
    }

    IEnumerator LoadLevelAsync()
    {
        yield return new WaitForSeconds(0.2f); // Sedikit delay untuk fade-in

        string nextScene = PlayerPrefs.GetString("NextScene", "Level_01_Wardcrest");

        AsyncOperation operation = SceneManager.LoadSceneAsync(nextScene);
        operation.allowSceneActivation = false;

        float smoothProgress = 0f;

        while (!operation.isDone)
        {
            timer += Time.deltaTime;

            // Unity hanya load sampai 0.9 → kita normalisasi jadi 1
            float targetProgress = Mathf.Clamp01(operation.progress / 0.9f);

            // Progress smooth (tidak meloncat)
            smoothProgress = Mathf.Lerp(smoothProgress, targetProgress, Time.deltaTime * 2f);

            // Gabungkan dengan timer agar loading tidak cepat banget
            float displayProgress = Mathf.Clamp01(smoothProgress * (timer / minimumLoadTime));

            loadingBar.value = displayProgress;
            percentageText.text = Mathf.RoundToInt(displayProgress * 100f) + "%";

            // Jika progress sudah penuh dan waktu minimum sudah lewat → fade out
            if (displayProgress >= 0.99f && timer >= minimumLoadTime)
            {
                yield return StartCoroutine(fadeController.FadeOut());
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
