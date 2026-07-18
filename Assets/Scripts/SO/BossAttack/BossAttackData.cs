using UnityEngine;

[CreateAssetMenu(fileName = "New Attack Data", menuName = "Boss/Attack Data")]
public class BossAttackData : ScriptableObject
{
    [Header("Attack Info")]
    public string attackName;
    public AttackType attackType;

    [Header("Spawn Settings")]
    public GameObject attackPrefab;
    public float spawnDelay = 0.5f; // หน่วงเวลาหลัง animation trigger
    public Vector3 spawnOffset = Vector3.zero;

    [Header("Damage")]
    public float damage = 20f;

    [Header("Visual")]
    public Color attackColor = Color.red;
    public float warningDuration = 1f;

    public enum AttackType
    {
        FireballRolling,    // ลูกไฟหยุดนิ่ง แสดง animation
        FireBreath,         // เส้นไฟตรงจากปาก
        FireGround          // ติดตาม player แล้วระเบิด
    }
}