using UnityEngine;

public class EnemyDetector : MonoBehaviour
{
    public static EnemyDetector instance;

    public EnemyAttack currentEnemy;
    public EnemyDefend currentDefendingEnemy;
    public Transform currentTarget;

    [Header("Target Indicator")]
    [Tooltip("ลาก Prefab ของ Target Indicator มาใส่ (Quad/Circle)")]
    public GameObject targetIndicatorPrefab;

    [Tooltip("ความสูงจากพื้นที่จะแสดง Indicator")]
    public float indicatorHeight = 0.1f;

    private GameObject currentIndicator;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        // อัพเดทตำแหน่ง Indicator ให้ติดตาม Target
        if (currentIndicator != null && currentTarget != null)
        {
            Vector3 indicatorPos = currentTarget.position;
            indicatorPos.y = indicatorHeight;
            currentIndicator.transform.position = indicatorPos;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (currentTarget != null) return;

        if (!other.CompareTag("Enemy")) return;

        // ===== EnemyAttack =====
        EnemyAttack enemy = other.GetComponentInParent<EnemyAttack>();
        if (enemy != null)
        {
            Debug.Log("found Enemy");
            currentEnemy = enemy;
            currentTarget = enemy.transform;
            ShowIndicator(currentTarget);
            return;
        }

        // ===== EnemyDefend =====
        EnemyDefend defendingEnemy = other.GetComponentInParent<EnemyDefend>();
        if (defendingEnemy != null)
        {
            Debug.Log("found DefendingEnemy");
            currentDefendingEnemy = defendingEnemy;
            currentTarget = defendingEnemy.transform;
            ShowIndicator(currentTarget);
            return;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (currentTarget == null) return;
        if (!other.CompareTag("Enemy")) return;

        // ออกจริง = target ปัจจุบัน
        if (other.transform == currentTarget ||
            other.transform.root == currentTarget)
        {
            ClearCurrentTarget();
        }
    }

    // ===== SHOW INDICATOR =====
    void ShowIndicator(Transform target)
    {
        if (targetIndicatorPrefab == null) return;

        // ลบ Indicator เก่า (ถ้ามี)
        HideIndicator();

        // สร้าง Indicator ใหม่
        Vector3 spawnPos = target.position;
        spawnPos.y = indicatorHeight;

        currentIndicator = Instantiate(targetIndicatorPrefab, spawnPos, Quaternion.Euler(90, 0, 0));
    }

    // ===== HIDE INDICATOR =====
    void HideIndicator()
    {
        if (currentIndicator != null)
        {
            Destroy(currentIndicator);
            currentIndicator = null;
        }
    }

    // ===== CLEAR ปกติ (ใช้กับ Exit) =====
    public void ClearCurrentTarget()
    {
        if (currentTarget == null) return;

        if (currentEnemy != null)
            Debug.Log("lost Enemy");

        if (currentDefendingEnemy != null)
            Debug.Log("lost DefendingEnemy");

        HideIndicator();

        currentEnemy = null;
        currentDefendingEnemy = null;
        currentTarget = null;
    }

    // ===== FORCE CLEAR (เรียกจากไฟล์อื่น) =====
    public void ForceClearTarget()
    {
        Debug.Log("Force Clear Target");

        HideIndicator();

        currentEnemy = null;
        currentDefendingEnemy = null;
        currentTarget = null;
    }

    // ===== GETTERS =====
    public bool HasEnemy() => currentTarget != null;
    public EnemyAttack GetEnemy() => currentEnemy;
    public EnemyDefend GetDefendingEnemy() => currentDefendingEnemy;
    public Transform GetTarget() => currentTarget;
    public bool IsDefendingEnemy() => currentDefendingEnemy != null;
}

