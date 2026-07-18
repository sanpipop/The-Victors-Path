using UnityEngine;
using UnityEngine.SceneManagement;

public class UIActions : MonoBehaviour
{
    public void NewGame()
    {
        GameManager.instance.NewGame();
    }

    public void Resume()
    {
        GameManager.instance.ResumeGame();
    }

    public void Pause()
    {
        GameManager.instance.PauseGame();
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
