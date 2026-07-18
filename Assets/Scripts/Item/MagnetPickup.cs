using UnityEngine;

public class MagnetPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        MagnetController magnet =
            other.GetComponentInChildren<MagnetController>();

        if (magnet != null)
        {
            magnet.ActivateMagnet();
        }

        gameObject.SetActive(false);
    }
}
