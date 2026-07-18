using UnityEngine;

public class EnemyDefend : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public Transform player;
    GameObject playerObj;

    [Header("Block Settings")]
    [Tooltip("ระยะที่เริ่มยกโล่บล็อค")]
    public float blockRange = 12f;
    
    [Tooltip("เวลาที่ยกโล่อยู่ (วินาที)")]
    public float blockDuration = 10f;
    
    [Header("Knockback (เมื่อตาย)")]
    public float knockbackForce = 15f;
    public float upwardForce = 5f;
    public float destroyDelay = 2f;

    [Header("Death Effect")]
    [Tooltip("Particle Effect เมื่อตาย (ระเบิด, ควัน, etc.)")]
    public GameObject deathEffectPrefab;

    [Tooltip("ตำแหน่ง Offset จากตัว Enemy")]
    public Vector3 deathEffectOffset = new Vector3(0, 1f, 0);
    
    [Header("Target Sphere")]
    public GameObject targetSphere;
    
    [Header("State (Debug)")]
    public bool isBlocking = false;
    public bool isDead = false;
    public bool hasWon = false;
    
    private Rigidbody rb;
    private float blockStartTime;
    private bool hasStartedBlocking = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        rb = GetComponentInParent<Rigidbody>();

        if (player == null)
        {
            playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }
    
    void Update()
    {
        if (isDead || hasWon) return;
        if (player == null) return;
        
        float distance = GetDistanceToPlayer();
        
        // เริ่มยกโล่เมื่อ Player เข้าใกล้
        if (!hasStartedBlocking && distance <= blockRange)
        {
            StartBlocking();
        }
        
        // หมดเวลาบล็อค
        if (isBlocking)
        {
            float blockTime = Time.time - blockStartTime;
            if (blockTime >= blockDuration)
            {
                StopBlocking();
            }
        }
    }
    
    float GetDistanceToPlayer()
    {
        Vector3 enemyPos = transform.position;
        Vector3 playerPos = player.position;
        return Vector2.Distance(
            new Vector2(enemyPos.x, enemyPos.z),
            new Vector2(playerPos.x, playerPos.z)
        );
    }
    
    public void StartBlocking()
    {
        if (isDead || isBlocking) return;
        
        isBlocking = true;
        hasStartedBlocking = true;
        blockStartTime = Time.time;
        
        
        animator.SetBool("IsBlocking", true);
    }
    
    public void StopBlocking()
    {
        if (!isBlocking) return;
        
        isBlocking = false;
        
        if (animator != null)
            animator.SetBool("IsBlocking", false);
    }
    
    public void Die()
    {
        if (isDead) return;
        
        isDead = true;
        isBlocking = false;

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
        
        if (animator != null)
        {
            animator.SetBool("IsBlocking", false);
            animator.SetTrigger("Die");
        }

        // Drop Items เมื่อตาย
        EnemyDropHandler dropHandler = GetComponent<EnemyDropHandler>();
        if (dropHandler != null)
        {
            dropHandler.DropItems();
        }
        
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            
            Vector3 force = Vector3.forward * knockbackForce + Vector3.up * upwardForce;
            rb.AddForce(force, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 2f, ForceMode.Impulse);
        }
        
        Destroy(gameObject, destroyDelay);
    }
    
    public void Win()
    {
        if (isDead || hasWon) return;
        
        hasWon = true;
        isBlocking = false;
        animator.SetBool("IsBlocking", false);
        animator.SetTrigger("Win");
        
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (isDead) return;
        
        if (other.CompareTag("EnemyDetector"))
        {
            HighlightTarget();
        }
        
        // ตรวจจับการโจมตีจาก Player
        if (other.CompareTag("Slash"))
        {
            DMGHitBox hitBox = other.GetComponent<DMGHitBox>();
            if (hitBox != null)
            {
                // Ultimate (ท่า F) → ตายเลย! ไม่สนใจโล่ 
                if (hitBox.isUltimateAttack || hitBox.isHeavyAttack)
                {
                    Die();
                    return;
                }
                else if (!hitBox.isHeavyAttack)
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
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, blockRange);
    }
}
