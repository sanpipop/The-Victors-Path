using UnityEngine;

/// <summary>
/// Component สำหรับจัดการ Drop Item เมื่อ Enemy ตาย
/// ใส่ไว้ที่ Enemy GameObject แล้วกำหนด Drop Table
/// </summary>
public class EnemyDropHandler : MonoBehaviour
{
    [Header("Drop Table")]
    [Tooltip("ลาก Drop Table SO มาใส่ที่นี่")]
    public DropTableSO dropTable;

    [Header("Drop Settings")]
    [Tooltip("ระยะห่างข้างหน้า Player ที่จะ Drop Item")]
    public float dropAheadDistance = 3f;

    [Tooltip("ความสูงที่จะ Drop Item")]
    public float dropHeight = 0.5f;

    /// <summary>
    /// เรียกใช้เมื่อ Enemy ตาย เพื่อสุ่ม Drop Item
    /// </summary>
    public void DropItems()
    {
        if (dropTable == null)
        {
            Debug.LogWarning($"[EnemyDropHandler] No Drop Table assigned on {gameObject.name}");
            return;
        }

        // หา Player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        
        Vector3 dropPosition;
        
        if (player != null)
        {
            // Drop ไปข้างหน้า Player (ใน Lane เดียวกับ Player)
            dropPosition = new Vector3(
                player.transform.position.x,  // Lane เดียวกับ Player
                dropHeight,
                player.transform.position.z + dropAheadDistance  // ข้างหน้า Player
            );
        }
        else
        {
            // ถ้าหา Player ไม่เจอ → Drop ที่ตำแหน่ง Enemy
            dropPosition = transform.position + Vector3.up * dropHeight;
        }

        dropTable.TryDropItems(dropPosition);
        Debug.Log($"[EnemyDropHandler] Dropped items at Z: {dropPosition.z}");
    }
}

