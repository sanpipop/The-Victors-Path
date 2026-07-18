using UnityEngine;
using UnityEngine.SceneManagement;

public class BossPortal : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("ชื่อ Scene ที่จะเปลี่ยนไป")]
    public string targetSceneName = "Boss";

    [Header("Optional Effects")]
    [Tooltip("เอฟเฟกต์ที่จะเล่นก่อนเปลี่ยน Scene")]
    public GameObject portalEffect;

    [Tooltip("เวลา Delay ก่อนเปลี่ยน Scene (วินาที)")]
    public float delayBeforeLoad = 0.5f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;
        Debug.Log("[BossPortal] Player entered! Loading Scene...");

        // ⭐ บันทึกระยะทางสะสมก่อนเปลี่ยน Scene
        if (TotalDistanceManager.instance != null)
        {
            TotalDistanceManager.instance.OnSceneTransition();
        }

        if (portalEffect != null)
            portalEffect.SetActive(true);

        Invoke(nameof(LoadTargetScene), delayBeforeLoad);
    }

    void LoadTargetScene()
    {
        SceneManager.LoadScene(targetSceneName);
    }
}