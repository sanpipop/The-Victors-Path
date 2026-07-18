using UnityEngine;

public class CoinItemSpawner : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Prefab")]
    public GameObject coinPrefab;

    [Header("Lane Settings")]
    public float laneDistance = 2.5f;

    [Tooltip("µÓáË¹è§ÈÙ¹Âì¡ÅÒ§¢Í§¶¹¹")]
    public float laneCenterX = 0f;

    [Header("Height")]
    public float spawnHeight = 0.6f;

    [Header("Rotation")]
    public Vector3 coinRotation = new Vector3(90, 0, 0);

    [Header("Line Settings")]
    public int minCoinsPerLine = 4;
    public int maxCoinsPerLine = 8;

    [Header("Spacing")]
    public float coinSpacing = 1.2f;

    [Header("Gap Between Lines")]
    public float minGapBetweenLines = 4f;
    public float maxGapBetweenLines = 8f;

    [Header("Spawn Distance")]
    public float spawnAheadDistance = 40f;

    private float nextSpawnZ;

    void Start()
    {
        nextSpawnZ = player.position.z + 10f;
    }

    void Update()
    {
        if (player.position.z + spawnAheadDistance > nextSpawnZ)
        {
            SpawnCoinLine();
        }
    }

    void SpawnCoinLine()
    {
        int laneIndex = Random.Range(-1, 2); // -1 0 1

        int coinCount = Random.Range(minCoinsPerLine, maxCoinsPerLine + 1);

        float laneX =
            laneCenterX +
            laneIndex * laneDistance;

        Quaternion rot = coinPrefab.transform.rotation;

        for (int i = 0; i < coinCount; i++)
        {
            Vector3 pos = new Vector3(
                laneX,
                spawnHeight,
                nextSpawnZ + i * coinSpacing
            );

            Instantiate(coinPrefab, pos, rot);
        }

        nextSpawnZ +=
            coinCount * coinSpacing +
            Random.Range(minGapBetweenLines, maxGapBetweenLines);
    }
}
