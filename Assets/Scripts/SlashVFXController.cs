using MaykerStudio.Demo;
using UnityEngine;

public class SlashVFXController : MonoBehaviour
{
    [Header("Slash Effects")]
    public GameObject NormalslashPrefab;
    public GameObject HeavyslashPrefab;
    public GameObject waveSlashPrefab;

    [Header("Spawn Point")]
    public Transform slashSpawnPoint;

    [Header("VFX Settings")]
    public float slashLifeTime = 0.4f;

    // เรียกจาก Animation Event
    public void PlayNormalSlash()
    {
        SpawnVFX(NormalslashPrefab);
    }
    public void PlayHeavySlash()
    {
        SpawnVFX(HeavyslashPrefab);
    }

    public void PlayWaveSlash()
    {
        if (waveSlashPrefab == null || slashSpawnPoint == null) return;

        // ใช้ทิศของโลกเท่านั้น (ไม่สน Player)
        Quaternion worldForwardRotation = Quaternion.LookRotation(Vector3.forward);

        Quaternion finalRotation =
            worldForwardRotation * waveSlashPrefab.transform.localRotation;

        GameObject fx = Instantiate(
            waveSlashPrefab,
            slashSpawnPoint.position,
            finalRotation
        );

        fx.GetComponent<Projectile>()?.Fire();
    }


    void SpawnVFX(GameObject prefab)
    {
        if (prefab == null || slashSpawnPoint == null) return;

        GameObject fx = Instantiate(prefab, slashSpawnPoint);

        fx.transform.localPosition = Vector3.zero;
        fx.transform.localRotation = prefab.transform.localRotation;

        Destroy(fx, slashLifeTime);
    }

}
