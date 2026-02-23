using UnityEngine;

public class GunSpawnManager : MonoBehaviour
{
    public PlayerUI playerUI;
    public GameObject gunPickupPrefab;
    public Transform spawnPoint;

    private bool gunSpawned = false;
    public int requiredKills = 8;

    void Update()
    {
        if (gunSpawned) return;
        if (playerUI == null) return;

        if (playerUI.GetZombieKilled() >= requiredKills)
        {
            SpawnGun();
        }
    }

    void SpawnGun()
    {
        if (gunPickupPrefab != null && spawnPoint != null)
        {
            Instantiate(gunPickupPrefab, spawnPoint.position, Quaternion.identity);
            gunSpawned = true;
            Debug.Log("Gun spawned at spawn point!");
        }
    }
}