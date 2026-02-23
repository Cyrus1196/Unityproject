using UnityEngine;

public class EnterBuilding : MonoBehaviour
{
    [SerializeField] private Transform teleportPoint;
    [SerializeField] private int requiredKills = 11;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        if (player.ZombieKillCount >= requiredKills)
        {
            // ✅ Allowed to enter
            other.transform.position = teleportPoint.position;
        }
        else
        {
            Debug.Log($"Need {requiredKills} zombie kills to enter. Current: {player.ZombieKillCount}");
        }
    }
}
