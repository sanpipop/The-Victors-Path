using UnityEngine;

public class DMGHitBox : MonoBehaviour
{
    [Header("Attack Type")] // ตั้งค่าอัตโนมัติจาก PlayerMovement
    public bool isHeavyAttack = false;
    public bool isUltimateAttack = false; // ถ้าเป็น Ultimate (ท่า F) จะฆ่าได้ทุกตัว
    public bool isUltimate = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            Destroy(other.gameObject);
        }
    }
    
}
