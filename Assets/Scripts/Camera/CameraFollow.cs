using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Follow")]
    public Vector3 offset;
    public float smoothSpeed = 8f;

    [Header("Lane Shift")]
    public float laneShiftAmount = 0.7f;

    [Header("GameOver Shake")]
    public float gameOverShakeStrength = 0.4f;
    public float shakeDecay = 10f;

    float baseCameraX;
    float currentShiftX;
    float targetShiftX;

    float shakeStrength;
    Vector3 shakeOffset;

    bool hasShaken = false;   // ⭐ กันสั่นซ้ำ
    GameManager gm;

    void Start()
    {
        gm = GameManager.instance;

        baseCameraX = transform.position.x;
        currentShiftX = 0f;
        targetShiftX = 0f;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 🔥 เช็ค Game Over ตรงนี้ที่เดียว
        if (gm != null && gm.IsGameOver)
        {
            // สั่งสั่นครั้งเดียว
            if (!hasShaken)
            {
                shakeStrength = gameOverShakeStrength;
                hasShaken = true;
            }

            DoShakeOnly();
            return;
        }

        // ---------- Follow ปกติ ----------
        currentShiftX = Mathf.Lerp(
            currentShiftX,
            targetShiftX,
            smoothSpeed * Time.deltaTime
        );

        Vector3 desiredPosition = new Vector3(
            baseCameraX + currentShiftX,
            target.position.y + offset.y,
            target.position.z + offset.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    void DoShakeOnly()
    {
        if (shakeStrength <= 0f) return;

        shakeOffset = Random.insideUnitSphere * shakeStrength;
        shakeOffset.z = 0f;

        shakeStrength = Mathf.Lerp(
            shakeStrength,
            0f,
            shakeDecay * Time.deltaTime
        );

        transform.position += shakeOffset;
    }

    // เรียกเมื่อเปลี่ยนเลน (เหมือนเดิม)
    public void OnLaneChanged(int lane)
    {
        if (lane == 0)
            targetShiftX = -laneShiftAmount;
        else if (lane == 2)
            targetShiftX = laneShiftAmount;
        else
            targetShiftX = 0f;
    }
}
