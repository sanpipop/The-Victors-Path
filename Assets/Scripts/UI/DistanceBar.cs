using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DistanceBar : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private Transform player;
    [SerializeField] private Slider distanceSlider;

    [Header("Distance Settings")]
    [SerializeField] private float maxDistance = 500f;

    [Header("Boss Doorway")]
    [SerializeField] private GameObject bossDoorwayPrefab;
    [SerializeField] private float doorwaySpawnDistance = 30f;

    [Header("Boss Scene (Fallback)")]
    [SerializeField] private string bossSceneName = "Boss";

    private float segmentStartZ; // ⭐ เก็บ Z เริ่มต้นของ Segment นี้
    private bool bossTriggered = false;

    void Start()
    {
        ResetSegmentDistance();
    }

    void Update()
    {
        if (player == null) return;

        // 🧪 DEBUG: กด P เพื่อไป Boss Scene ทันที
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("[DEBUG] Skipping to Boss!");
            bossTriggered = true;

            if (distanceSlider != null)
                distanceSlider.value = maxDistance;

            BossFight();
            return;
        }
#endif

        // อัปเดต Total Distance (ทำต่อเนื่อง)
        if (TotalDistanceManager.instance != null)
        {
            TotalDistanceManager.instance.UpdateDistance(player);
        }

        // อัปเดต Segment Distance (รีเซ็ตทุกครั้งที่เข้า Segment)
        float currentZ = player.position.z;
        float segmentDistance = currentZ - segmentStartZ;
        segmentDistance = Mathf.Clamp(segmentDistance, 0f, maxDistance);

        distanceSlider.value = segmentDistance;

        // เช็คว่าถึง Boss Distance หรือยัง
        if (!bossTriggered && segmentDistance >= maxDistance)
        {
            bossTriggered = true;
            BossFight();
        }
    }

    void BossFight()
    {
        Debug.Log("[DistanceBar] BOSS FIGHT! Spawning Doorway...");

        if (bossDoorwayPrefab != null)
        {
            SpawnBossDoorway();
        }
        else
        {
            Debug.LogWarning("[DistanceBar] No Doorway Prefab! Loading Boss Scene...");
            SceneManager.LoadScene(bossSceneName);
        }
    }

    void SpawnBossDoorway()
    {
        StopAllSpawners();
        float lastFloorEndZ = FindLastFloorEndZ();

        Vector3 spawnPos = new Vector3(0f, 0f, lastFloorEndZ);
        Instantiate(bossDoorwayPrefab, spawnPos, Quaternion.identity);

        Debug.Log($"[DistanceBar] Spawned Doorway at Z: {spawnPos.z}");
    }

    float FindLastFloorEndZ()
    {
        float maxZ = player.position.z + doorwaySpawnDistance;
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);

        foreach (var obj in allObjects)
        {
            if (obj.name.Contains("Floor"))
            {
                float floorEndZ = obj.transform.position.z + 10f;
                if (floorEndZ > maxZ)
                    maxZ = floorEndZ;
            }
        }

        return maxZ;
    }

    void StopAllSpawners()
    {
        var spawners = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        foreach (var spawner in spawners)
        {
            if (spawner.GetType().Name == "TerrainSpawner" ||
                spawner.GetType().Name == "Segment")
            {
                spawner.enabled = false;
            }
        }

        var itemSpawner = FindFirstObjectByType<ItemSpawner>();
        if (itemSpawner != null)
            itemSpawner.enabled = false;
    }

    // ⭐ รีเซ็ต Segment Distance (เรียกตอน Start และเมื่อกลับจาก Boss)
    void ResetSegmentDistance()
    {
        if (player != null)
            segmentStartZ = player.position.z;

        if (distanceSlider != null)
        {
            distanceSlider.minValue = 0f;
            distanceSlider.maxValue = maxDistance;
            distanceSlider.value = 0f;
        }

        bossTriggered = false;
        Debug.Log($"[DistanceBar] Reset Segment at Z={segmentStartZ}");
    }
}