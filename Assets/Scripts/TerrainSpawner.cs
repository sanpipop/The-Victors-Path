using UnityEngine;
using System.Collections.Generic;

public class TerrainSpawner : MonoBehaviour
{
    [Header("Terrain Settings")]
    public GameObject terrainPrefab;       // Prefab ของ Terrain (ลาก Section01 มาใส่)
    public Transform player;               // ผู้เล่น (ลาก Ty@Running มาใส่)
    public int numberOfTerrains = 3;       // จำนวน Terrain ที่จะ spawn
    public float terrainLength = 50f;      // ความยาวของ Terrain แต่ละชิ้น

    private List<GameObject> activeTerrains = new List<GameObject>();
    private float spawnZ = 0f;
    private float safeZone = 30f;          // ระยะห่างก่อนที่จะ spawn Terrain ใหม่

    private void Start()
    {
        if (player == null)
        {
            // หา Player อัตโนมัติถ้าไม่ได้ตั้งค่า
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        // สร้าง Terrain เริ่มต้น
        for (int i = 0; i < numberOfTerrains; i++)
        {
            SpawnTerrain();
        }
    }

    private void Update()
    {
        if (player == null) return;

        // ถ้าผู้เล่นเดินไปถึงจุดที่ต้อง spawn Terrain ใหม่
        if (player.position.z - safeZone > (spawnZ - numberOfTerrains * terrainLength))
        {
            SpawnTerrain();
            DeleteOldTerrain();
        }
    }

    private void SpawnTerrain()
    {
        GameObject terrain;
        
        if (terrainPrefab != null)
        {
            terrain = Instantiate(terrainPrefab, new Vector3(0, 0, spawnZ), Quaternion.identity);
            terrain.tag = "Ground";
        }
        else
        {
            // ถ้าไม่มี Prefab ให้สร้าง Plane แทน
            terrain = GameObject.CreatePrimitive(PrimitiveType.Plane);
            terrain.transform.position = new Vector3(0, 0, spawnZ);
            terrain.transform.localScale = new Vector3(3, 1, terrainLength / 10f);
            terrain.tag = "Ground";
            
            // เปลี่ยนสี
            Renderer renderer = terrain.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = new Color(0.8f, 0.7f, 0.4f); // สีน้ำตาลอ่อน
            }
        }

        activeTerrains.Add(terrain);
        spawnZ += terrainLength;
    }

    private void DeleteOldTerrain()
    {
        // ลบ Terrain ที่อยู่ไกลจากผู้เล่นแล้ว
        if (activeTerrains.Count > 0)
        {
            Destroy(activeTerrains[0]);
            activeTerrains.RemoveAt(0);
        }
    }
}
