using UnityEngine;

/// <summary>
/// Animation และ Highlight สำหรับ Target Indicator
/// - หมุน
/// - Pulse (ขยาย-หด)
/// - กระพริบ
/// </summary>
public class TargetIndicatorEffect : MonoBehaviour
{
    [Header("Rotation")]
    [Tooltip("เปิดใช้งานการหมุน")]
    public bool enableRotation = true;

    [Tooltip("ความเร็วในการหมุน (degrees/second)")]
    public float rotateSpeed = 120f;

    [Header("Pulse (ขยาย-หด)")]
    [Tooltip("เปิดใช้งาน Pulse")]
    public bool enablePulse = true;

    [Tooltip("ขนาดต่ำสุด")]
    public float minScale = 1.5f;

    [Tooltip("ขนาดสูงสุด")]
    public float maxScale = 2.5f;

    [Tooltip("ความเร็ว Pulse")]
    public float pulseSpeed = 3f;

    [Header("Fade (กระพริบ)")]
    [Tooltip("เปิดใช้งานกระพริบ")]
    public bool enableFade = false;

    [Tooltip("Alpha ต่ำสุด")]
    public float minAlpha = 0.2f;

    [Tooltip("Alpha สูงสุด")]
    public float maxAlpha = 0.6f;

    [Tooltip("ความเร็วกระพริบ")]
    public float fadeSpeed = 2f;

    [Header("Color Animation")]
    [Tooltip("เปิดใช้งานเปลี่ยนสี")]
    public bool enableColorChange = false;

    [Tooltip("สีที่ 1")]
    public Color color1 = Color.red;

    [Tooltip("สีที่ 2")]
    public Color color2 = Color.yellow;

    [Tooltip("ความเร็วเปลี่ยนสี")]
    public float colorSpeed = 2f;

    private Vector3 originalScale;
    private SpriteRenderer spriteRenderer;
    private MeshRenderer meshRenderer;
    private Material material;

    void Start()
    {
        originalScale = transform.localScale;

        // หา Renderer
        spriteRenderer = GetComponent<SpriteRenderer>();
        meshRenderer = GetComponent<MeshRenderer>();

        if (meshRenderer != null)
        {
            material = meshRenderer.material;
        }
    }

    void Update()
    {
        // หมุน
        if (enableRotation)
        {
            transform.Rotate(Vector3.forward * rotateSpeed * Time.deltaTime);
        }

        // Pulse (ขยาย-หด)
        if (enablePulse)
        {
            float scale = Mathf.Lerp(minScale, maxScale, (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
            transform.localScale = Vector3.one * scale;
        }

        // Fade (กระพริบ)
        if (enableFade)
        {
            float alpha = Mathf.Lerp(minAlpha, maxAlpha, (Mathf.Sin(Time.time * fadeSpeed) + 1f) / 2f);
            SetAlpha(alpha);
        }

        // Color Animation
        if (enableColorChange)
        {
            float t = (Mathf.Sin(Time.time * colorSpeed) + 1f) / 2f;
            Color newColor = Color.Lerp(color1, color2, t);
            SetColor(newColor);
        }
    }

    void SetAlpha(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = alpha;
            spriteRenderer.color = c;
        }
        else if (material != null)
        {
            Color c = material.color;
            c.a = alpha;
            material.color = c;
        }
    }

    void SetColor(Color color)
    {
        if (spriteRenderer != null)
        {
            color.a = spriteRenderer.color.a;
            spriteRenderer.color = color;
        }
        else if (material != null)
        {
            color.a = material.color.a;
            material.color = color;
        }
    }
}
