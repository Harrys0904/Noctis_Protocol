using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject settingsPanel;

    public void StartGame()
    {
        // Simpan info level yang ingin diload
        PlayerPrefs.SetString("NextScene", "Level_01_Wardcrest");


        // Load loading screen
        SceneManager.LoadScene("LoadingScreen");
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game Closed");
    }
}
