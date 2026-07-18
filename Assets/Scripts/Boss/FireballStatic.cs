using UnityEngine;
using UnityEngine.AI;

public class FireballStatic : MonoBehaviour
{
    [Header("Tags")]
    public string bossTag = "Boss";
    public string playerTag = "Player";

    [Header("Damage")]
    public float damage = 20f;

    [Header("Rotation")]
    public Vector3 rotateSpeed = new Vector3(0, 180f, 0);

    [Header("Lifetime")]
    public float lifetime = 4f;

    Transform boss;

    void Start()
    {
        boss = GameObject.FindGameObjectWithTag(bossTag)?.transform;
        if (boss == null)
        {
            Destroy(gameObject);
            return;
        }

        // ✅ ไม่ต้องแก้ไขตำแหน่ง X เพราะ BossAIController ตั้งค่าให้แล้ว
        // เก็บแค่ Y และ Z จากบอส แต่รักษา X ที่ spawn มา
        Vector3 currentPos = transform.position; // มี X จาก currentTargetLaneX แล้ว
        currentPos.y = boss.position.y;
        currentPos.z = boss.position.z;
        transform.position = currentPos;

        // Collider (ต้องมีอยู่แล้วหรือเพิ่มก็ได้)
        if (!TryGetComponent<Collider>(out var col))
        {
            col = gameObject.AddComponent<SphereCollider>();
        }
        col.isTrigger = true;

        // NavMesh Obstacle (นิ่ง!)
        NavMeshObstacle nav = gameObject.AddComponent<NavMeshObstacle>();
        nav.carving = true;
        nav.shape = NavMeshObstacleShape.Capsule;
        nav.radius = 0.8f;
        nav.height = 1.6f;

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // หมุนอยู่กับที่ เหมือนกลิ้ง
        transform.Rotate(rotateSpeed * Time.deltaTime, Space.Self);
    }
}