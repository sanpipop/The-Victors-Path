using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class FireBreathStatic : MonoBehaviour
{
    [Header("Tags")]
    public string playerTag = "Player";
    public string bossTag = "Boss";

    [Header("Size")]
    public float length = 10f;
    public float width = 2f;
    public float height = 1.5f;

    [Header("Damage")]
    public float damage = 15f;
    public float damageInterval = 0.5f;
    float lastDamageTime = -999f;

    [Header("Lifetime")]
    public float lifetime = 3f;
    public float colliderEnableDelay = 1f;

    [Header("Movement")]
    public float moveSpeed = 12f;

    Transform boss;
    Vector3 fireDir;
    float lockedX;
    float fixedY;
    float mouthOffset = 0.5f;

    Rigidbody rb;
    BoxCollider col;

    void Start()
    {
        boss = GameObject.FindGameObjectWithTag(bossTag)?.transform;
        Transform player = GameObject.FindGameObjectWithTag(playerTag)?.transform;
        if (boss == null || player == null)
        {
            Destroy(gameObject);
            return;
        }

        // ล็อกเลน
        lockedX = transform.position.x;
        fixedY = boss.position.y;

        fireDir = Vector3.back;
        fireDir.y = 0;

        transform.position = new Vector3(lockedX, fixedY, boss.position.z + mouthOffset);
        transform.rotation = Quaternion.LookRotation(fireDir);

        // ---------- Rigidbody ----------
        rb = gameObject.GetComponent<Rigidbody>();

        // ---------- Collider ----------
        col = gameObject.GetComponent<BoxCollider>();
        col.enabled = false; // ปิด

        // ---------- NavMesh ----------
        NavMeshObstacle nav = gameObject.AddComponent<NavMeshObstacle>();
        nav.carving = true;
        nav.shape = NavMeshObstacleShape.Box;
        nav.size = col.size;
        nav.center = col.center;

        // เปิด collider หลัง delay
        StartCoroutine(EnableColliderAfterDelay());

        Destroy(gameObject, lifetime);
    }

    IEnumerator EnableColliderAfterDelay()
    {
        yield return new WaitForSeconds(colliderEnableDelay);

        col.enabled = true;
        Physics.SyncTransforms();
    }

    void FixedUpdate()
    {
        if (boss == null) return;

        transform.position = new Vector3(
            lockedX,
            fixedY,
            boss.position.z + mouthOffset
        );
    }
}
