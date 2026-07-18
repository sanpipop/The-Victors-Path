using UnityEngine;

public class TotalDistanceManager : MonoBehaviour
{
    public static TotalDistanceManager instance;

    private float accumulatedDistance = 0f;
    private float currentSceneStartZ = 0f;
    private float lastPlayerZ = 0f;

    public float totalDistance { get; private set; }

    private bool isCounting = true;

    void Awake()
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

    void Update()
    {
        // ⭐ DEBUG: กด P เพิ่มระยะทาง +500
        if (Input.GetKeyDown(KeyCode.P))
        {
            AddDebugDistance(500f);
        }
    }

    public void InitializeDistance(Transform player)
    {
        currentSceneStartZ = player.position.z;
        lastPlayerZ = player.position.z;
        totalDistance = accumulatedDistance;
        isCounting = true;

        Debug.Log($"[TotalDistance] Init Scene - StartZ={currentSceneStartZ:F1}, Accumulated={accumulatedDistance:F1}");
    }

    public void UpdateDistance(Transform player)
    {
        if (!isCounting) return;

        float currentZ = player.position.z;
        float distanceInThisScene = currentZ - currentSceneStartZ;
        totalDistance = accumulatedDistance + distanceInThisScene;

        lastPlayerZ = currentZ;
    }

    public void OnSceneTransition()
    {
        accumulatedDistance = totalDistance;
        Debug.Log($"[TotalDistance] Scene Transition - Accumulated={accumulatedDistance:F1}");
    }

    public void StopCounting()
    {
        isCounting = false;
    }

    public void ResumeCounting()
    {
        isCounting = true;
    }

    public void SaveHighScore()
    {
        float high = PlayerPrefs.GetFloat("HIGH_SCORE", 0f);
        if (totalDistance > high)
        {
            PlayerPrefs.SetFloat("HIGH_SCORE", totalDistance);
            Debug.Log($"[TotalDistance] New High Score: {totalDistance:F0}m");
        }
    }

    public void ResetForNewGame()
    {
        totalDistance = 0f;
        accumulatedDistance = 0f;
        currentSceneStartZ = 0f;
        isCounting = true;
        Debug.Log("[TotalDistance] Reset for New Game");
    }

    // ⭐ DEBUG METHOD
    /// <summary>
    /// เพิ่มระยะทางแบบ Debug (ไม่เปลี่ยนตำแหน่ง Player)
    /// </summary>
    public void AddDebugDistance(float amount)
    {
        accumulatedDistance += amount;
        totalDistance += amount;
        Debug.Log($"[DEBUG] Added {amount}m | Total: {totalDistance:F0}m");
    }
}