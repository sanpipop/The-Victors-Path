using UnityEngine;

public class CollectCoin : MonoBehaviour
{
    public float magnetSpeed = 18f;

    Transform player;
    bool isMagneted = false;

    private void Update()
    {
        if (isMagneted && player != null)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position + Vector3.up * 1f,
                magnetSpeed * Time.deltaTime
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // ถ้า collider นี้มี MagnetController
        MagnetController magnet =
            other.GetComponent<MagnetController>();

        if (magnet != null)
        {
            player = magnet.transform.root;
            isMagneted = true;
            return;
        }

        // ชนผู้เล่น = เก็บ
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddCoin(1);
            AudioManager.instance.PlaySFX(AudioManager.instance.collectItem);
            Destroy(gameObject);
        }
    }

}
