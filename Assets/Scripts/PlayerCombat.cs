using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("References")]
    public EnemyDetector enemyDetector;

    [Header("Dash Attack")]
    public float dashSpeed = 12f;
    public float attackOffset = 1.5f;

    bool isDashing;
    Animator animator;

    AudioManager sfx;
    
    private void Awake()
    {
        animator = GetComponent<Animator>();
        sfx = AudioManager.instance;
    }

    public void InitDashAndTrigger(string clickState) // clickState is "LeftClick" or "RightClick"
    {
        if (isDashing) return;

        if (!enemyDetector.HasEnemy()) return;

        // ตรวจสอบประเภท Enemy
        EnemyDefend defendingEnemy = enemyDetector.GetDefendingEnemy();
        EnemyAttack normalEnemy = enemyDetector.GetEnemy();
        
        //// กรณี DefendingEnemy
        //if (defendingEnemy != null)
        //{
        //    if (defendingEnemy.isBlocking)
        //    {
        //        // ถ้ายกโล่อยู่ → ต้องตีหนัก (คลิกขวา) เท่านั้น!
        //        if (clickState == "LeftClick")
        //        {
        //            return;
        //        }
        //    }
        //}
        
        //// กรณี Enemy ปกติ
        //if (normalEnemy != null)
        //{
        //    // Enemy ปกติ → ต้องตีเบา (คลิกซ้าย) เท่านั้น!
        //    if (clickState == "RightClick")
        //    {
        //        return;
        //    }
        //}

        Transform target = enemyDetector.GetTarget();
        if (target != null)
        {
            StartCoroutine(DashToTarget(target, clickState));
        }
    }

    IEnumerator DashToTarget(Transform target, string clickState)
    {
        isDashing = true;

        while (target != null)
        {
            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;

            float dist = toTarget.magnitude;

            if (dist <= attackOffset)
                break;

            Vector3 move = toTarget.normalized * dashSpeed * Time.deltaTime;
            transform.position += move;

            yield return null;
        }

        isDashing = false;
    }
}
