using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("MainMenu")]
    public GameObject mainMenuGroup;
    [Header("Option Panels")]
    public GameObject optionPanel;
    // ฟังก์ชันเรียกไป Scene ที่ 1
    public void GoToGameScene()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.NewGame();
        }

        SceneManager.LoadScene(1);
    }


    // เปิด Option Panel
    public void OpenOption()
    {
        optionPanel.SetActive(true);
        mainMenuGroup.SetActive(false);
    }



    // (เผื่อใช้) ออกจากเกม
    public void QuitGame()
    {
        Application.Quit();
    }
}