using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Coin")]
    public int coinCount = 0;

    [Header("UI")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI distanceText; // แสดง Total Distance
    public GameObject pausePanel;

    public bool IsGameOver = false;
    public bool IsPaused = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateCoinUI();
        ResumeGame();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !IsGameOver)
        {
            TogglePause();
        }

        UpdateDistanceUI(); // อัปเดต UI จาก TotalDistanceManager
    }

    // ================== COIN ==================
    public void AddCoin(int amount = 1)
    {
        coinCount += amount;
        UpdateCoinUI();
    }

    public void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = coinCount.ToString();
    }

    // ================== DISTANCE ==================
    public void UpdateDistanceUI()
    {
        if (distanceText != null && TotalDistanceManager.instance != null)
        {
            distanceText.text = $"{TotalDistanceManager.instance.totalDistance:F0} m";
        }
    }

    public void PlayerDied()
    {
        Debug.Log("PlayerDied | coinCount = " + coinCount);

        IsGameOver = true;

        if (GoldTotal.instance != null)
        {
            GoldTotal.instance.AddGold(coinCount);
        }
        else
        {
            Debug.LogError("GoldTotal.instance == null");
        }

        if (TotalDistanceManager.instance != null)
        {
            TotalDistanceManager.instance.StopCounting();
            TotalDistanceManager.instance.SaveHighScore();
        }
    }


    // ================== PAUSE ==================
    public void TogglePause()
    {
        if (!IsPaused)
            PauseGame();
        else
            ResumeGame();
    }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void NewGame()
    {
        coinCount = 0;
        IsGameOver = false;
        Time.timeScale = 1f;

        if (TotalDistanceManager.instance != null)
        {
            TotalDistanceManager.instance.ResetForNewGame();
        }

        SceneManager.LoadScene("Segment");
    }


    public void ReloadCurrentScene()
    {
        NewGame();
    }
}