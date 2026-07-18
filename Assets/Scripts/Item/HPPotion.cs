using UnityEngine;

public class HPPotion : MonoBehaviour
{
    public float healAmount = 30f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player != null && player.healthBar != null)
        {
            player.healthBar.AddHP(healAmount);
        }

        gameObject.SetActive(false);
    }
}
