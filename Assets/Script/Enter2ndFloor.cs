using UnityEngine;

public class Enter2ndFloor : MonoBehaviour
{
    [SerializeField] private Transform teleportPoint;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Teleport player
        other.transform.position = teleportPoint.position;
    }
}
