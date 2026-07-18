using UnityEngine;

using UnityEngine.UI;

using UnityEngine.SceneManagement;
using System.Collections;



public class Boss : MonoBehaviour

{

    [Header("UI")]

    public Slider hpSlider;



    [Header("Target")]

    public Transform player;



    [Header("Model / Animator")]

    public Animator animator;

    public Transform model;



    [Header("HP")]

    public float maxHP = 200f;

    float currentHP;

    public bool isDead = false;



    [Header("Follow Z")]

    public float zOffset = 15f;

    public float followSpeed = 6f;



    [Header("Y Control")]

    public float flyingY = -3f;

    public float groundY = 0f;

    public float yMoveSpeed = 8f;



    [Header("Door")]

    public GameObject doorPrefab;

    private bool doorSpawned = false;

    [Header("Explosion Effect")]
    public GameObject explosionPrefab;
    public Transform explosionPoint; // ⭐ จุดที่ลากใส่เอง


    float fixedX;

    float currentYOffset;

    bool isDying = false;
    public float deathDelay = 3f; // ⏱️ รอ 5 วินาที


    void Start()

    {

        if (player == null)

            player = GameObject.FindGameObjectWithTag("Player")?.transform;



        if (animator == null)

            animator = GetComponentInChildren<Animator>();



        if (model == null)

            model = animator.transform;



        animator.applyRootMotion = false;



        currentHP = maxHP;

        fixedX = transform.position.x;

        currentYOffset = model.localPosition.y;



        if (hpSlider != null)

        {

            hpSlider.maxValue = maxHP;

            hpSlider.value = currentHP;

        }

    }



    void Update()

    {

        // ===== TEST: กด L ฆ่าบอสทันที =====

        if (!isDead && Input.GetKeyDown(KeyCode.L))

        {

            TakeDamage(maxHP);

        }

    }



    void LateUpdate()
    {
        if (player == null || animator == null) return;


        // ระหว่างกำลังตาย (5 วิ) ยัง Follow ได้ตามเดิม
        Vector3 pos = transform.position;
        pos.z = player.position.z + zOffset;
        pos.x = fixedX;
        transform.position = pos;
    }




    // ===== DAMAGE =====

    public void TakeDamage(float dmg)
    {
        if (isDead || isDying) return;

        currentHP -= dmg;
        currentHP = Mathf.Clamp(currentHP, 0f, maxHP);

        if (hpSlider != null)
            hpSlider.value = currentHP;

        if (currentHP <= 0f)
        {
            StartDeathSequence();
        }
    }

    void SpawnExplosionAtPoint()
    {
        // ⛔ ไม่ Instantiate ถ้า Scene กำลังเปลี่ยน
        if (!gameObject.scene.isLoaded) return;

        if (explosionPrefab == null)
        {
            Debug.LogWarning("[Boss] Explosion prefab is NULL");
            return;
        }

        if (explosionPoint == null)
        {
            Debug.LogWarning("[Boss] Explosion point is NULL");
            return;
        }

        // ⭐ instantiate เป็น child ของ explosionPoint
        GameObject explosion = Instantiate(
            explosionPrefab,
            explosionPoint
        );

        explosion.transform.localPosition = Vector3.zero;
        explosion.transform.localRotation = Quaternion.identity;
    }



    void StartDeathSequence()
    {
        if (isDying) return;

        isDying = true;

        // ▶️ เล่น animation ตายทันที
        animator.SetTrigger("Die");

        if (hpSlider != null)
            hpSlider.gameObject.SetActive(false);

        // ⏱️ รอ 5 วิ ก่อนตายจริง
        StartCoroutine(DeathDelayCoroutine());
    }

    IEnumerator DeathDelayCoroutine()
    {
        yield return new WaitForSeconds(deathDelay);

        isDead = true; // ☠️ ตายจริงตรงนี้

        // 💥 ระเบิดที่จุดที่ลากมา
        SpawnExplosionAtPoint();
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);


        Segment.stopSegment = true;
        Debug.Log("Boss defeated (logic dead)");

        // ===== Spawn Door =====
        if (!doorSpawned && doorPrefab != null)
        {
            float z = FindLastFloorEndZ();
            Vector3 spawnPos = new Vector3(0f, 0f, z);
            Instantiate(doorPrefab, spawnPos, Quaternion.identity);
            doorSpawned = true;

            Debug.Log($"[Boss] Door spawned at Z: {z}");
        }
    }




    float FindLastFloorEndZ()

    {

        float maxZ = float.MinValue;



        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);



        foreach (var obj in allObjects)

        {

            if (!obj.name.Contains("Floor")) continue;



            float z = obj.transform.position.z;



            if (z > maxZ)

                maxZ = z;

        }



        // ต่อท้าย Segment (ยาว 35)

        return maxZ + 35f;

    }



    void Die()

    {

        if (isDead) return;



        isDead = true;

        animator.SetTrigger("Die");





        if (hpSlider != null)

            hpSlider.gameObject.SetActive(false);



        Segment.stopSegment = true; // ⭐ หยุด Segment ทั้งระบบ

        Debug.Log("Boss defeated!");



        // ===== Spawn Door =====

        if (!doorSpawned && doorPrefab != null)

        {

            float z = FindLastFloorEndZ();



            Vector3 spawnPos = new Vector3(

                0f,

                0f,

                z

            );



            Instantiate(doorPrefab, spawnPos, Quaternion.identity);

            doorSpawned = true;



            Debug.Log($"[Boss] Door spawned at Z: {z}");

        }

    }



    public float GetHealthPercentage()

    {

        return currentHP / maxHP;

    }



    private void OnTriggerEnter(Collider other)

    {

        if (isDead) return;



        if (other.CompareTag("Slash"))

        {

            TakeDamage(50f);

        }

    }

}

