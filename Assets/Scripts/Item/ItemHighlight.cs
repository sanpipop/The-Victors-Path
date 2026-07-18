using UnityEngine;

/// <summary>
/// ทำให้ Item เด่นขึ้นด้วย Effect ต่างๆ
/// - หมุน (Rotate)
/// - ลอยขึ้น-ลง (Float/Bobbing)
/// - Glow (Point Light)
/// </summary>
public class ItemHighlight : MonoBehaviour
{
    [Header("Rotation")]
    [Tooltip("ความเร็วในการหมุน (degrees/second)")]
    public float rotateSpeed = 90f;

    [Tooltip("แกนที่จะหมุน")]
    public Vector3 rotateAxis = Vector3.up;

    [Header("Float/Bobbing")]
    [Tooltip("เปิดใช้งานการลอยขึ้น-ลง")]
    public bool enableFloat = true;

    [Tooltip("ความสูงที่ลอย")]
    public float floatHeight = 0.3f;

    [Tooltip("ความเร็วในการลอย")]
    public float floatSpeed = 2f;

    [Header("Glow Light")]
    [Tooltip("เปิดใช้งาน Glow Light")]
    public bool enableGlow = true;

    [Tooltip("สีของ Glow")]
    public Color glowColor = new Color(1f, 0.9f, 0.5f); // สีทอง

    [Tooltip("ความสว่างของ Glow")]
    public float glowIntensity = 1.5f;

    [Tooltip("ระยะของ Glow")]
    public float glowRange = 3f;

    [Header("Pulse Effect")]
    [Tooltip("เปิดใช้งาน Pulse (ขยาย-หด)")]
    public bool enablePulse = false;

    [Tooltip("ขนาดที่ขยาย")]
    public float pulseScale = 0.1f;

    [Tooltip("ความเร็ว Pulse")]
    public float pulseSpeed = 3f;

    private Vector3 startPosition;
    private Vector3 originalScale;
    private Light glowLight;

    void Start()
    {
        startPosition = transform.position;
        originalScale = transform.localScale;

        // สร้าง Glow Light ถ้าเปิดใช้งาน
        if (enableGlow)
        {
            CreateGlowLight();
        }
    }

    void Update()
    {
        // หมุน
        if (rotateSpeed > 0)
        {
            transform.Rotate(rotateAxis * rotateSpeed * Time.deltaTime);
        }

        // ลอยขึ้น-ลง
        if (enableFloat)
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }

        // Pulse (ขยาย-หด)
        if (enablePulse)
        {
            float scale = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseScale;
            transform.localScale = originalScale * scale;
        }
    }

    void CreateGlowLight()
    {
        // สร้าง Light ใหม่
        GameObject lightObj = new GameObject("GlowLight");
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = Vector3.zero;

        glowLight = lightObj.AddComponent<Light>();
        glowLight.type = LightType.Point;
        glowLight.color = glowColor;
        glowLight.intensity = glowIntensity;
        glowLight.range = glowRange;
        glowLight.shadows = LightShadows.None;
    }

    // อัพเดทตำแหน่งเริ่มต้น (ใช้เมื่อ Item ถูกย้าย)
    public void UpdateStartPosition()
    {
        startPosition = transform.position;
    }
}
