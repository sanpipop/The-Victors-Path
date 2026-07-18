using UnityEngine;
using UnityEngine.UI;

public class HPBar : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHP = 100f;
    public float currentHP = 100f;

    [Header("UI")]
    public Slider hpSlider;

    void Start()
    {
        currentHP = maxHP;

        hpSlider.minValue = 0;
        hpSlider.maxValue = maxHP;
        hpSlider.value = currentHP;
    }

    // โดนดาเมจ
    public void TakeDamage(float damage, bool hitObstacle) // เลือดลดครั้งนี้จาก obstacle ไหม
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        hpSlider.value = currentHP;

        // HP หมด = ตาย
        if (currentHP <= 0)
        {
            PlayerMovement player =
                Object.FindAnyObjectByType<PlayerMovement>();

            if (player != null)
            {
                player.Die();
                if (hitObstacle)
                {
                    player.PlayHitDeathAnim();
                }
                else
                {
                    player.PlayHPDeathAnim();
                }
            }
        }
    }

    // ฟื้นเลือด
    public void AddHP(float amount)
    {
        currentHP += amount;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        hpSlider.value = currentHP;
    }
}
