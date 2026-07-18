using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossAIController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator animator;
    public Transform attackSpawnPoint;
    private Boss bossScript;

    [Header("AI Settings")]
    public float decisionInterval = 2f;
    public float attackRange = 20f;
    public float attackCooldown = 1.5f;

    [Header("Lane Positions")]
    public float leftLaneX = 0.88f;
    public float middleLaneX = 2.88f;
    public float rightLaneX = 4.88f;
    public float laneDetectionThreshold = 2f;

    [Header("Attack Behavior")]
    [Range(0f, 1f)] public float smartTargetChance = 1f;
    public float attackAnimationDuration = 2f;
    public bool enableAI = true;

    [Header("Attack Data")]
    public List<BossAttackData> availableAttacks = new List<BossAttackData>();

    private float lastDecisionTime;
    private float lastAttackTime;
    private bool isAttacking = false;
    private PlayerLane currentPlayerLane;
    private float currentTargetLaneX;

    public enum PlayerLane
    {
        Left,
        Middle,
        Right
    }

    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        bossScript = GetComponent<Boss>();

        if (attackSpawnPoint == null)
        {
            GameObject sp = new GameObject("AttackSpawnPoint");
            sp.transform.parent = transform;
            sp.transform.localPosition = new Vector3(0, 2, 2);
            attackSpawnPoint = sp.transform;
        }

        lastDecisionTime = Time.time;
        lastAttackTime = Time.time - attackCooldown;
    }

    void Update()
    {
        if (!enableAI || player == null || animator == null) return;
        if (bossScript != null && bossScript.isDead) return;

        currentPlayerLane = GetPlayerLane(player.position.x);

        if (Time.time - lastDecisionTime >= decisionInterval)
        {
            MakeDecision();
            lastDecisionTime = Time.time;
        }
    }

    void MakeDecision()
    {
        if (isAttacking) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange && Time.time - lastAttackTime >= attackCooldown)
        {
            ChooseAndPerformAttack();
        }
    }

    void ChooseAndPerformAttack()
    {
        if (availableAttacks.Count == 0)
        {
            Debug.LogWarning("No attacks available!");
            return;
        }

        BossAttackData attackData = availableAttacks[Random.Range(0, availableAttacks.Count)];
        string animationName = DecideAnimationAttack(currentPlayerLane);

        currentTargetLaneX = GetLanePosition(currentPlayerLane);

        PerformAttack(animationName, attackData);
    }

    string DecideAnimationAttack(PlayerLane playerLane)
    {
        bool useSmart = Random.value < smartTargetChance;

        if (useSmart)
        {
            return GetAttackForLane(playerLane);
        }
        else
        {
            return GetRandomAttack();
        }
    }

    PlayerLane GetPlayerLane(float playerX)
    {
        float distToLeft = Mathf.Abs(playerX - leftLaneX);
        float distToMiddle = Mathf.Abs(playerX - middleLaneX);
        float distToRight = Mathf.Abs(playerX - rightLaneX);

        if (distToLeft < distToMiddle && distToLeft < distToRight)
            return PlayerLane.Left;
        else if (distToRight < distToMiddle && distToRight < distToLeft)
            return PlayerLane.Right;
        else
            return PlayerLane.Middle;
    }

    float GetLanePosition(PlayerLane lane)
    {
        switch (lane)
        {
            case PlayerLane.Left: return leftLaneX;
            case PlayerLane.Right: return rightLaneX;
            case PlayerLane.Middle:
            default: return middleLaneX;
        }
    }

    string GetAttackForLane(PlayerLane lane)
    {
        switch (lane)
        {
            case PlayerLane.Left: return "LeftAttack";
            case PlayerLane.Right: return "RightAttack";
            case PlayerLane.Middle:
            default: return "MiddleAttack";
        }
    }

    string GetRandomAttack()
    {
        int random = Random.Range(0, 3);
        switch (random)
        {
            case 0: return "LeftAttack";
            case 1: return "MiddleAttack";
            case 2: return "RightAttack";
            default: return "MiddleAttack";
        }
    }

    void PerformAttack(string animationName, BossAttackData attackData)
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        Debug.Log($"Boss attacking {animationName} at Lane X: {currentTargetLaneX} (Player at {currentPlayerLane})");

        ResetAllAttackBools();
        animator.SetBool(animationName, true);
        StartCoroutine(SpawnAttackWithDelay(attackData, attackData.spawnDelay));
        StartCoroutine(ResetAttackState(animationName, attackAnimationDuration));
    }

    void ResetAllAttackBools()
    {
        animator.SetBool("LeftAttack", false);
        animator.SetBool("MiddleAttack", false);
        animator.SetBool("RightAttack", false);
    }

    IEnumerator SpawnAttackWithDelay(BossAttackData attackData, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (attackData.attackPrefab == null)
        {
            Debug.LogWarning($"Attack prefab is null for {attackData.attackName}");
            yield break;
        }

        // ✨ Spawn ที่ตำแหน่งเลนที่ต้องการ
        Vector3 spawnPos = attackSpawnPoint.position + attackData.spawnOffset;
        spawnPos.x = currentTargetLaneX;

        GameObject attackObj = Instantiate(attackData.attackPrefab, spawnPos, Quaternion.identity);

        switch (attackData.attackType)
        {
            case BossAttackData.AttackType.FireballRolling:
                SetupFireball(attackObj, attackData);
                break;
            case BossAttackData.AttackType.FireBreath:
                SetupFireBreath(attackObj, attackData);
                break;
            case BossAttackData.AttackType.FireGround:
                SetupFireGround(attackObj, attackData);
                break;
        }
    }

    void SetupFireball(GameObject fireball, BossAttackData data)
    {
        var script = fireball.GetComponent<FireballStatic>();
        if (script != null)
        {
            script.damage = data.damage;
        }
        // ✨ FireballStatic จะเกิดที่ spawnPos.x ที่กำหนดไว้แล้ว (currentTargetLaneX)
    }

    void SetupFireBreath(GameObject breath, BossAttackData data)
    {
        var script = breath.GetComponent<FireBreathStatic>();
        if (script != null)
        {
            script.damage = data.damage;
        }
        // ✨ FireBreathStatic จะใช้ player.position.x โดยอัตโนมัติ
        // หรือถ้าต้องการควบคุม ให้แก้ใน FireBreathStatic ให้รับตำแหน่ง spawn แทน player
    }

    void SetupFireGround(GameObject ground, BossAttackData data)
    {
        var script = ground.GetComponent<FireGroundTracking>();
        if (script != null)
        {
            script.damage = data.damage;
            script.warningDuration = data.warningDuration;
        }
        // ✨ FireGroundTracking จะล็อก X จาก player.position.x โดยอัตโนมัติ
        // ถ้าต้องการควบคุมเลน ต้องแก้ FireGroundTracking ให้มี public method รับค่า
    }

    IEnumerator ResetAttackState(string attackType, float delay)
    {
        yield return new WaitForSeconds(delay);
        animator.SetBool(attackType, false);
        isAttacking = false;
    }

    public void StopAI() { enableAI = false; }
    public void StartAI() { enableAI = true; }

    void OnDrawGizmosSelected()
    {
        if (player == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, player.position);

        Gizmos.color = Color.cyan;
        float baseZ = transform.position.z;

        Gizmos.DrawLine(
            new Vector3(leftLaneX, 0, baseZ - 10),
            new Vector3(leftLaneX, 5, baseZ + 10)
        );

        Gizmos.DrawLine(
            new Vector3(middleLaneX, 0, baseZ - 10),
            new Vector3(middleLaneX, 5, baseZ + 10)
        );

        Gizmos.DrawLine(
            new Vector3(rightLaneX, 0, baseZ - 10),
            new Vector3(rightLaneX, 5, baseZ + 10)
        );

#if UNITY_EDITOR
        UnityEditor.Handles.Label(
            new Vector3(leftLaneX, 6, baseZ),
            $"LEFT ({leftLaneX})"
        );
        UnityEditor.Handles.Label(
            new Vector3(middleLaneX, 6, baseZ),
            $"MIDDLE ({middleLaneX})"
        );
        UnityEditor.Handles.Label(
            new Vector3(rightLaneX, 6, baseZ),
            $"RIGHT ({rightLaneX})"
        );

        UnityEditor.Handles.color = Color.green;
        UnityEditor.Handles.Label(
            player.position + Vector3.up * 2,
            $"Player Lane: {GetPlayerLane(player.position.x)}"
        );
#endif
    }
}