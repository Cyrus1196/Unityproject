using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum WeaponChoice
    {
        None,
        Bat,
        Crowbar
    }

    public WeaponChoice selectedWeapon = WeaponChoice.None;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}