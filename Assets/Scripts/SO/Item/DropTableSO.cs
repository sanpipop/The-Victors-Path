using UnityEngine;

/// <summary>
/// ScriptableObject สำหรับกำหนด Drop Item จาก Enemy
/// สามารถกำหนด Item หลายชนิดพร้อมโอกาสดรอปแยกกันได้
/// </summary>
[CreateAssetMenu(
    fileName = "NewDropTable",
    menuName = "EndlessRun/Drop Table"
)]
public class DropTableSO : ScriptableObject
{
    [System.Serializable]
    public class DropEntry
    {
        [Tooltip("Item ที่จะ Drop")]
        public ItemSO item;

        [Tooltip("โอกาส Drop (0-1), เช่น 0.2 = 20%")]
        [Range(0f, 1f)]
        public float dropChance = 0.2f;

        [Tooltip("จำนวนที่ Drop (Min)")]
        public int minAmount = 1;

        [Tooltip("จำนวนที่ Drop (Max)")]
        public int maxAmount = 1;
    }

    [Header("Drop Settings")]
    [Tooltip("รายการ Item ที่สามารถ Drop ได้")]
    public DropEntry[] dropEntries;

    [Header("Spawn Settings")]
    [Tooltip("ความสูงจากพื้นที่ Item จะ Spawn")]
    public float spawnHeightOffset = 0.5f;

    [Tooltip("ระยะกระจายตัวของ Item")]
    public float spreadRadius = 0.5f;

    /// <summary>
    /// สุ่ม Drop Item ตาม Drop Rate ที่กำหนด
    /// </summary>
    /// <param name="spawnPosition">ตำแหน่งที่ Enemy ตาย</param>
    public void TryDropItems(Vector3 spawnPosition)
    {
        if (dropEntries == null || dropEntries.Length == 0) return;

        foreach (var entry in dropEntries)
        {
            if (entry.item == null || entry.item.prefab == null) continue;

            // สุ่มว่าจะ Drop หรือไม่
            if (Random.value <= entry.dropChance)
            {
                int amount = Random.Range(entry.minAmount, entry.maxAmount + 1);

                for (int i = 0; i < amount; i++)
                {
                    SpawnItem(entry.item, spawnPosition);
                }
            }
        }
    }

    /// <summary>
    /// Spawn Item ที่ตำแหน่งที่กำหนด พร้อมกระจายตัวเล็กน้อย
    /// </summary>
    private void SpawnItem(ItemSO item, Vector3 basePosition)
    {
        // กระจายตำแหน่งเฉพาะแกน Z เพื่อไม่ให้หลุดจาก Lane
        Vector3 randomOffset = new Vector3(
            0f,  // ไม่กระจายแกน X (เพื่อให้อยู่ใน Lane เดิม)
            spawnHeightOffset,
            Random.Range(-spreadRadius, spreadRadius)  // กระจายเฉพาะแกน Z
        );

        Vector3 spawnPos = basePosition + randomOffset;
        Quaternion rotation = Quaternion.Euler(item.rotation);

        Object.Instantiate(item.prefab, spawnPos, rotation);
    }
}
