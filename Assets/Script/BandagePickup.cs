using UnityEngine;

public class BandagePickup : MonoBehaviour
{
    public int healAmount = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            // Optional: don't waste bandage if HP is full
            player.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}