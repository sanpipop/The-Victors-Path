using UnityEngine;

/// <summary>
/// Power-Up อมตะ + วิ่งเร็ว
/// เมื่อเก็บแล้ว Player จะ:
/// - วิ่งเร็วขึ้น
/// - อมตะ (ไม่โดน damage)
/// - ชน Obstacle → ทำลาย Obstacle
/// - ชน Enemy → Enemy ตาย
/// </summary>
public class InvinciblePowerUp : MonoBehaviour
{
    [Header("Power-Up Settings")]
    [Tooltip("ระยะเวลาที่พลังคงอยู่ (วินาที)")]
    public float duration = 5f;

    [Tooltip("ความเร็วที่เพิ่มขึ้น (บวกเพิ่มจากค่าเดิม)")]
    public float speedBoost = 10f;

    [Header("Visual Effects")]
    [Tooltip("สีที่จะเปลี่ยนตอนอมตะ")]
    public Color invincibleColor = new Color(1f, 0.8f, 0f, 1f); // สีทอง

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            // เปิดโหมดอมตะ
            player.ActivateInvincibility(duration, speedBoost, invincibleColor);
            
            // ซ่อน/ทำลาย Item
            gameObject.SetActive(false);
        }
    }
}
