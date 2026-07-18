using UnityEngine;
using System.Collections;

public class MagnetController : MonoBehaviour
{
    public SphereCollider magnetCollider;
    public float magnetDuration = 8f;

    Coroutine magnetRoutine;

    private void Awake()
    {
        magnetCollider.enabled = false;
    }

    public void ActivateMagnet()
    {
        if (magnetRoutine != null)
            StopCoroutine(magnetRoutine);

        magnetRoutine = StartCoroutine(MagnetTimer());
    }

    IEnumerator MagnetTimer()
    {
        magnetCollider.enabled = true;
        yield return new WaitForSeconds(magnetDuration);
        magnetCollider.enabled = false;
    }
}
