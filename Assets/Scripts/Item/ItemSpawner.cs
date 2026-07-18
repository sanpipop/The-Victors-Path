using UnityEngine;

[System.Serializable]
public class SpawnItem
{
    public string itemName;
    public GameObject prefab;

    [Header("Rotation")]
    public Vector3 rotation;

    [Range(0f, 1f)]
    public float chance = 0.5f;

    public int minPerLine = 1;
    public int maxPerLine = 5;
}

public class ItemSpawner : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Items")]
    public SpawnItem[] items;

    [Header("Lane Settings")]
    public float laneDistance = 2.5f;
    public float laneCenterX = 0f;

    [Header("Height")]
    public float spawnHeight = 0.6f;

    [Header("Spacing")]
    public float itemSpacing = 1.2f;

    [Header("Gap Between Lines")]
    public float minGapBetweenLines = 4f;
    public float maxGapBetweenLines = 8f;

    [Header("Spawn Distance")]
    public float spawnAheadDistance = 40f;

    [Header("Obstacle Check (Tag)")]
    public string obstacleTag = "Obstacle";
    public Vector3 checkBoxSize = new Vector3(0.8f, 1f, 0.8f);

    private float nextSpawnZ;

    void Start()
    {
        nextSpawnZ = player.position.z + 10f;
    }

    void Update()
    {
        if (player.position.z + spawnAheadDistance > nextSpawnZ)
        {
            SpawnItemLine();
        }
    }

    void SpawnItemLine()
    {
        SpawnItem item = GetRandomItem();
        if (item == null) return;

        int laneIndex = Random.Range(-1, 2);
        int count = Random.Range(item.minPerLine, item.maxPerLine + 1);

        float laneX = laneCenterX + laneIndex * laneDistance;
        Quaternion rot = Quaternion.Euler(item.rotation);

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = new Vector3(
                laneX,
                spawnHeight,
                nextSpawnZ + i * itemSpacing
            );

            if (!IsObstacleAtPosition(pos))
            {
                Instantiate(item.prefab, pos, rot);
            }
        }

        nextSpawnZ +=
            count * itemSpacing +
            Random.Range(minGapBetweenLines, maxGapBetweenLines);
    }

    SpawnItem GetRandomItem()
    {
        float total = 0f;
        foreach (var i in items)
            total += i.chance;

        float rand = Random.Range(0, total);
        float current = 0f;

        foreach (var i in items)
        {
            current += i.chance;
            if (rand <= current)
                return i;
        }

        return null;
    }

    bool IsObstacleAtPosition(Vector3 position)
    {
        Collider[] hits = Physics.OverlapBox(
            position,
            checkBoxSize * 0.5f,
            Quaternion.identity
        );

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag(obstacleTag))
                return true;
        }

        return false;
    }
}
