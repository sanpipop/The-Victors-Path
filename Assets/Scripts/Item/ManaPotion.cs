using UnityEngine;

public class ManaPotion : MonoBehaviour
{
    public float manaAmount = 30f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player != null && player.manaBar != null)
        {
            player.manaBar.AddMana(manaAmount);
        }

        gameObject.SetActive(false);
    }
}
