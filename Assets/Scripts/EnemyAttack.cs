using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyAttack : MonoBehaviour
{
    // Components
    Animator animator;
    Transform player;
    GameObject playerObj;
    Rigidbody rb;
    Collider col;

    [Header("State")]
    public bool isDead = false;
    bool isAttacking = false;
    bool hasAttackedThisEncounter = false;
    float lastAttackTime = -999f;

    [Header("Attack Settings")]
    public float attackRange = 8f;
    public float attackCooldown = 1.5f;

    [Header("Knockback")]
    public float knockbackForce = 15f;
    public float upwardForce = 5f;
    public float destroyDelay = 1.5f;

    [Header("Death Effect")]
    [Tooltip("Particle Effect เมื่อตาย (ระเบิด, ควัน, etc.)")]
    public GameObject deathEffectPrefab;

    [Tooltip("ตำแหน่ง Offset จากตัว Enemy")]
    public Vector3 deathEffectOffset = new Vector3(0, 1f, 0);

    [Header("Target UI")]
    public GameObject targetSphere;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();

        animator = GetComponent<Animator>();

        playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
        
    }

    void Update()
    {
        if (isDead || player == null) return;

        float distanceXZ = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(player.position.x, player.position.z)
        );

        if (distanceXZ <= attackRange)
        {
            if (!isAttacking && !hasAttackedThisEncounter &&
                Time.time - lastAttackTime >= attackCooldown)
            {
                Attack();
                hasAttackedThisEncounter = true;
            }
        }
        else if (distanceXZ > attackRange + 2f)
        {
            hasAttackedThisEncounter = false;
        }
    }

    void Attack()
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        animator.SetTrigger("Attack");
        Invoke(nameof(ResetAttack), 1.2f);
    }

    void ResetAttack()
    {
        isAttacking = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (other.CompareTag("Slash"))
        {
            DMGHitBox hitBox = other.GetComponent<DMGHitBox>();
            if (hitBox != null)
            {
                // Ultimate (ท่า F) → ตายเลย! ไม่สนใจโล่
                if (hitBox.isUltimateAttack || !hitBox.isHeavyAttack)
                {
                    Die();
                    return;
                }
                else if (hitBox.isHeavyAttack)
                {
                    playerObj.GetComponent<PlayerMovement>().healthBar.TakeDamage(20f, false);
                    playerObj.GetComponent<PlayerMovement>().TurnOffFaceEnemy();
                    playerObj.GetComponent<PlayerMovement>().PlayHurtSFX();
                    playerObj.GetComponent<PlayerMovement>().PlayAnimationHurt();
                    EnemyDetector.instance.ForceClearTarget();
                    GetComponent<Collider>().enabled = false;
                    return;
                }
            }
        }

        if (other.CompareTag("EnemyDetector"))
        {
            HighlightTarget();
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        // ⭐ ปิด Target Indicator (ทั้ง 2 แบบ)
        if (EnemyDetector.instance != null)
        {
            EnemyDetector.instance.ForceClearTarget();
        }

        // ปิด Indicator ที่เป็น child ใน Prefab
        if (targetSphere != null)
        {
            targetSphere.SetActive(false);
        }

        // 💥 Death Effect จะระเบิดตอน OnDestroy()

        animator.SetTrigger("Die");

        // Drop Items เมื่อตาย
        EnemyDropHandler dropHandler = GetComponent<EnemyDropHandler>();
        if (dropHandler != null)
        {
            dropHandler.DropItems();
        }

        rb.isKinematic = false;
        rb.useGravity = true;

        Vector3 force =
            Vector3.forward * knockbackForce +
            Vector3.up * upwardForce;

        rb.AddForce(force, ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * 2f, ForceMode.Impulse);

        Destroy(gameObject, destroyDelay);
    }

    public void HighlightTarget()
    {
        if (targetSphere != null)
            targetSphere.SetActive(true);
    }

    /// <summary>
    /// Spawn Death Effect (Particle) เมื่อ Enemy ตาย
    /// </summary>
    void SpawnDeathEffect()
    {
        if (deathEffectPrefab == null) return;

        Vector3 spawnPos = transform.position + deathEffectOffset;
        GameObject effect = Instantiate(deathEffectPrefab, spawnPos, Quaternion.identity);

        // ลบ Effect หลังจากเล่นจบ (ถ้าไม่ได้ตั้ง Stop Action = Destroy)
        Destroy(effect, 3f);
    }

    /// <summary>
    /// เรียกเมื่อ Enemy ถูก Destroy - ระเบิดตอนนี้!
    /// </summary>
    void OnDestroy()
    {
        // ⛔ ไม่ Instantiate ถ้า Scene กำลังเปลี่ยน
        if (!gameObject.scene.isLoaded) return;

        // ระเบิดตอน Destroy จริงๆ (ถ้าตายจากการถูกฆ่า)
        if (isDead && deathEffectPrefab != null)
        {
            Vector3 spawnPos = transform.position + deathEffectOffset;
            GameObject effect = Instantiate(deathEffectPrefab, spawnPos, Quaternion.identity);
            Destroy(effect, 3f);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
