using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene"); // ganti nama scene gameplaymu
    }

    public void OpenSettings()
    {
        // aktifkan panel settings
        Debug.Log("Open settings panel");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();
    }
}
