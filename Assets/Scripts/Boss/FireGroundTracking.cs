using UnityEngine;
using System.Collections;

public class FireGroundTracking : MonoBehaviour
{
    [Header("Tags")]
    public string bossTag = "Boss";

    [Header("Spawn Offset")]
    public float forwardOffset = 2.5f; // ระยะหน้าบอส

    [Header("Timing")]
    public float warningDuration = 1.5f;
    public float activeDuration = 3f;

    [Header("Damage")]
    public float damage = 20f;
    public float damageInterval = 0.5f;

    [Header("References")]
    public GameObject warningCircle;
    public GameObject spike;

    Transform boss;
    bool isActive;

    void Start()
    {
        boss = GameObject.FindGameObjectWithTag(bossTag)?.transform;
        if (boss == null)
        {
            Destroy(gameObject);
            return;
        }

        // ✅ รักษาตำแหน่ง X ที่ BossAIController ตั้งค่าไว้ (currentTargetLaneX)
        Vector3 spawnPos = transform.position; // มี X จาก currentTargetLaneX แล้ว
        spawnPos.z = boss.position.z + forwardOffset; // ตั้ง Z ให้อยู่หน้าบอส
        spawnPos.y = 0; // หรือค่าที่ต้องการ
        transform.position = spawnPos;

        // หันตามบอส (เผื่อเอาไปใช้กับ FX)
        transform.rotation = boss.rotation;

        // เริ่ม: warning ON / spike OFF
        if (warningCircle) warningCircle.SetActive(true);
        if (spike) spike.SetActive(false);

        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        // ช่วงเตือน
        yield return new WaitForSeconds(warningDuration);

        // เปิด spike
        if (warningCircle) warningCircle.SetActive(false);
        if (spike) spike.SetActive(true);
        isActive = true;

        yield return new WaitForSeconds(activeDuration);
        Destroy(gameObject);
    }
}