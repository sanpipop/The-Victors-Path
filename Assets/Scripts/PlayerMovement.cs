using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI;

public class PlayerMovement : MonoBehaviour
{
    float targetX;
    AudioManager sfx;
    DMGHitBox hitBox;

    // Components
    Animator animator;
    Rigidbody rb;
    CapsuleCollider col;
    public UseSkill useSkill;
    public ManaBar manaBar;
    public HPBar healthBar;
    public GameObject dmgHitBox;
    public CameraFollow cameraFollow;
    PlayerCombat playerCombat;

    private bool outOfMana = false;
    // Movement
    [Header("Movement")]
    public float forwardSpeed = 10f;
    public float laneDistance = 2.5f;
    public float laneChangeSpeed = 10f;

    // Lane Turn
    [Header("Lane Turn")]
    public float turnAngle = 10f;      // องศาหันซ้ายขวา
    public float turnSpeed = 10f;
    private float targetTurnY = 0f;

    // Jump
    [Header("Jump Parameters")]
    public float jumpForce = 15f;
    public float gravityMultiplier = 2.5f; // ดึงลงตลอดเวลา

    // Slide
    [Header("Slide Parameters")]
    public float slideTime = 0.7f;
    private bool isSliding = false;

    // Collider Size
    [Header("Collider Size")]
    float normalHeight;
    Vector3 normalCenter;

    public float slideHeight = 1f;
    public Vector3 slideCenter = new Vector3(0, 0.5f, 0);

    // Lane
    private int currentLane = 1; // 0=ซ้าย,1=กลาง,2=ขวา
    private float startX;

    // Player State
    public bool isGrounded = true;
    private bool isDead = false;
    private bool isAttacking = false;
    private bool isWaveSlash = false;
    private bool isFaceEnemy = false;

    // ⚡ Invincibility Power-Up
    [Header("Invincibility")]
    public bool isInvincible = false;
    private float originalSpeed;
    private Renderer playerRenderer;
    private Color originalColor;

    // HP minus
    private float GetHit = 20f;
    private float BumpToObstacle = 100f;
    public enum AttackType
    {
        Left,
        Right
    }


    // UI
    public GameObject newGameButton;
    public TextMeshProUGUI waveSlashText;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        col = GetComponent<CapsuleCollider>();
        playerCombat = GetComponent<PlayerCombat>();
        hitBox = dmgHitBox.GetComponent<DMGHitBox>();
        sfx = AudioManager.instance;

        normalHeight = col.height;
        normalCenter = col.center;

        startX = transform.position.x;
        targetX = startX;

        // เก็บค่า Speed เดิม และหา Renderer
        originalSpeed = forwardSpeed;
        playerRenderer = GetComponentInChildren<Renderer>();
        if (playerRenderer != null)
            originalColor = playerRenderer.material.color;

        if (TotalDistanceManager.instance != null)
        {
            TotalDistanceManager.instance.InitializeDistance(transform);
        }

    }

    void Update()
    {
        if (!isDead && TotalDistanceManager.instance != null)
            TotalDistanceManager.instance.UpdateDistance(transform);

        if (isDead) return;

        // Change Lane
        if (Input.GetKeyDown(KeyCode.A))
            ChangeLane(-1);
        else if (Input.GetKeyDown(KeyCode.D))
            ChangeLane(1);

        // Smooth Turn
        Quaternion targetRotation = Quaternion.Euler(0, targetTurnY, 0);
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );
        targetTurnY = Mathf.Lerp(targetTurnY, 0f, turnSpeed * Time.deltaTime);

        // Move Forward
        if(!isFaceEnemy) transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        // Change Lane Position
        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(
            pos.x,
            targetX,
            laneChangeSpeed * Time.deltaTime
        );
        transform.position = pos;

        // Slide
        if (Input.GetKeyDown(KeyCode.S) && !isSliding && !isAttacking)
        {
            StartCoroutine(Slide());
            if (sfx != null) sfx.PlaySFX(sfx.slide);
        }

        // Jump
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            if (isSliding)
            {
                StopCoroutine(Slide());
                isSliding = false;
                animator.SetBool("isSliding", false);
                SetNormalCollider();
            }

            isGrounded = false;
            isAttacking = false;

            animator.SetBool("isGround", false);
            animator.SetTrigger("Jump");

            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                0f,
                rb.linearVelocity.z
            );

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            if (sfx != null) sfx.PlaySFX(sfx.jump);
        }

        // ❌ ถ้าคลิกบน UI ไม่ให้ฟัน
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        // Attack
        if (CanAttack() && Input.GetMouseButtonDown(0))
        {
            if (isWaveSlash)
            {
                if (!manaBar.UseMana(20f))
                {
                    outOfMana = true;
                    waveSlashText.text = "OUT OF MANA";
                    return; // มานาไม่พอ ฟันไม่ออก
                }
                // Wave Slash (ท่า F) = Ultimate! ฆ่าได้ทุกตัว
                SetHitBoxUltimate();
                animator.SetTrigger("LeftClick");
                
            }
            else
            {
                // คลิกซ้าย = ตีเบา
                SetHitBoxHeavyATK(false);
                playerCombat.InitDashAndTrigger("LeftClick");
                animator.SetTrigger("LeftClick");
            }
        }

        if (CanAttack() && Input.GetMouseButtonDown(1))
        {
            if (!isWaveSlash)
            {
                // คลิกขวา = ตีหนัก
                SetHitBoxHeavyATK(true);
                playerCombat.InitDashAndTrigger("RightClick");
                animator.SetTrigger("RightClick");
            }
        }

        // Wave Slash
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (outOfMana)
                return;

            isWaveSlash = !isWaveSlash;
            animator.SetBool("WaveSlash", isWaveSlash);
            waveSlashText.text = isWaveSlash ? "Wave Slash!!" : "...";

            useSkill.Toggle();
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;

        // Gravity
        rb.AddForce(
            Physics.gravity * (gravityMultiplier - 1),
            ForceMode.Acceleration
        );
    }



    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            animator.SetBool("isGround", true);
            isGrounded = true;
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            // ⚡ ถ้าอมตะ → ทำลาย Obstacle แทน
            if (isInvincible)
            {
                Debug.Log("[INVINCIBLE] Destroyed Obstacle!");
                Destroy(collision.gameObject);
                return;
            }

            healthBar.TakeDamage(BumpToObstacle, true);
            if (sfx != null) sfx.PlaySFX(sfx.hitObstacle);
            PlayHitDeathAnim();
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            // ⚡ ถ้าอมตะ → ฆ่า Enemy แทน
            if (isInvincible)
            {
                Debug.Log("[INVINCIBLE] Killed Enemy!");
                KillEnemy(collision.gameObject);
                return;
            }

            if (isAttacking)
                isFaceEnemy = true;
            else
            {
                healthBar.TakeDamage(GetHit, false);
                PlayAnimationHurt();
                if (EnemyDetector.instance != null)
                    EnemyDetector.instance.ForceClearTarget();
                if (sfx != null) sfx.PlaySFX(sfx.playerHurt);
                print("Player Hit by Enemy");
                // 🔥 ปิด Collider ของ Enemy ที่ชนเรา
                Collider enemyCol = collision.gameObject.GetComponent<Collider>();
                if (enemyCol != null)
                {
                    enemyCol.enabled = false;
                    Destroy(enemyCol.gameObject, 2f);
                }
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            isFaceEnemy = false;
        }
    }

    // Slide Coroutine
    IEnumerator Slide()
    {
        isSliding = true;
        animator.SetBool("isSliding", true);
        SetSlideCollider();

        if (!isGrounded)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                0f,
                rb.linearVelocity.z
            );

            rb.AddForce(Vector3.down * 15f, ForceMode.Impulse);
        }

        yield return new WaitForSeconds(slideTime);

        animator.SetBool("isSliding", false);
        SetNormalCollider();
        isSliding = false;
    }

    // Functions
    void ChangeLane(int direction)
    {
        currentLane += direction;
        currentLane = Mathf.Clamp(currentLane, 0, 2);

        targetTurnY = direction * turnAngle;
        targetX = startX + (currentLane - 1) * laneDistance;
        cameraFollow.OnLaneChanged(currentLane);
    }

    void SetNormalCollider()
    {
        col.height = normalHeight;
        col.center = normalCenter;
    }

    void SetSlideCollider()
    {
        col.height = slideHeight;
        col.center = slideCenter;
    }

    void OpenHitDmg()
    {
        dmgHitBox.SetActive(true);
    }
    void CloseHitDmg()
    {
        dmgHitBox.SetActive(false);
    }

    void StartAttackState()
    {
        isAttacking = true;
    }

    void EndAttackState()
    {
        isAttacking = false;
    }

    
    
    public void TurnOffFaceEnemy()
    {
        isFaceEnemy = false;
    }


    public bool CanAttack()
    {
        return isGrounded && !isSliding && !isDead && !isAttacking;
    }
    
    /// ตั้งค่าประเภทการโจมตีให้ HitBox
    void SetHitBoxHeavyATK(bool isHeavy)
    {
        if (hitBox != null)
        {
            hitBox.isHeavyAttack = isHeavy;
            hitBox.isUltimateAttack = false;
        }
    }
    
    /// ตั้งค่าเป็น Ultimate (ท่า F) ฆ่าได้ทุกตัว
    void SetHitBoxUltimate()
    {
        if (hitBox != null)
        {
            hitBox.isHeavyAttack = false;
            hitBox.isUltimateAttack = true;
        }
    }
    public void PlayNormalSlashSFX()
    {
        if (sfx != null) sfx.PlaySFX(sfx.slashNormal);
    }

    public void PlayHeavySlashSFX()
    {
        if (sfx != null) sfx.PlaySFX(sfx.slashHigh);
    }

    public void PlayWaveSlashSFX()
    {
        if (sfx != null) sfx.PlaySFX(sfx.waveSlash);
    }
    public void PlayHurtSFX()
    {
        if (sfx != null) sfx.PlaySFX(sfx.playerHurt);
    }

    public void PlayAnimationHurt()
    {
        animator.SetTrigger("Hurt");
    }

    public void PlayHitDeathAnim()
    {
        animator.SetTrigger("hitDeath");
    }
    public void PlayHPDeathAnim()
    {
        animator.SetTrigger("hpDeath");
    }


    public void Die()
    {
        if (isDead) return;

        GameManager.instance.PlayerDied();
        GameManager.instance.IsGameOver = true;
        TotalDistanceManager.instance.SaveHighScore();
        isDead = true;
        if (sfx != null) sfx.PlaySFX(sfx.playerDie);
        newGameButton.SetActive(true);

        rb.linearVelocity = new Vector3(0f, -5f, 0f);
        rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
    }

    // ================= INVINCIBILITY POWER-UP =================

    /// <summary>
    /// เปิดโหมดอมตะ + วิ่งเร็ว
    /// </summary>
    public void ActivateInvincibility(float duration, float speedBoost, Color color)
    {
        if (isInvincible) return; // ถ้าอมตะอยู่แล้ว ไม่ต้องเปิดซ้ำ

        StartCoroutine(InvincibilityCoroutine(duration, speedBoost, color));
    }

    IEnumerator InvincibilityCoroutine(float duration, float speedBoost, Color color)
    {
        // เปิดโหมดอมตะ
        isInvincible = true;
        forwardSpeed = originalSpeed + speedBoost;

        // เปลี่ยนสี (Visual Feedback)
        if (playerRenderer != null)
            playerRenderer.material.color = color;

        Debug.Log($"[INVINCIBLE] Activated! Speed: {forwardSpeed}, Duration: {duration}s");

        // รอจนหมดเวลา
        yield return new WaitForSeconds(duration);

        // ปิดโหมดอมตะ
        DeactivateInvincibility();
    }

    void DeactivateInvincibility()
    {
        isInvincible = false;
        forwardSpeed = originalSpeed;

        // คืนค่าสีเดิม
        if (playerRenderer != null)
            playerRenderer.material.color = originalColor;

        Debug.Log("[INVINCIBLE] Deactivated!");
    }

    /// <summary>
    /// ฆ่า Enemy เมื่อชนตอนอมตะ
    /// </summary>
    void KillEnemy(GameObject enemyObj)
    {
        // ลองหา EnemyAttack
        EnemyAttack enemyAttack = enemyObj.GetComponent<EnemyAttack>();
        if (enemyAttack != null)
        {
            enemyAttack.Die();
            return;
        }

        // ลองหา EnemyDefend
        EnemyDefend enemyDefend = enemyObj.GetComponent<EnemyDefend>();
        if (enemyDefend != null)
        {
            enemyDefend.Die();
            return;
        }

        // ถ้าไม่มี script Enemy → ทำลายเลย
        Destroy(enemyObj);
    }

}
