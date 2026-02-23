using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [Header("Health")]
    public Slider healthSlider;
    public TextMeshProUGUI healthText;

    [Header("Zombie Kill Counter")]
    public TextMeshProUGUI zombieKillText;
    private int zombieKilled = 0;

    [Header("Gun & Ammo UI")]
    public GameObject gunAmmoPanel;
    public Image gunIconImage;
    public Image[] ammoBulletIcons;
    public TextMeshProUGUI ammoText;

    [Header("Gun Animation")]
    public Sprite[] gunIconSprites;
    public float animationSpeed = 0.1f;

    [Header("Ammo Icons")]
    public Sprite ammoSprite;
    public Sprite emptyAmmoSprite;

    [Header("Pickup Feedback (Optional)")]
    public TextMeshProUGUI pickupText;
    public float pickupTextDuration = 1.2f;

    private int currentSpriteIndex = 0;
    private float animationTimer = 0f;
    private float pickupTimer = 0f;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (gunAmmoPanel != null)
            gunAmmoPanel.SetActive(false);

        if (zombieKillText != null)
            zombieKillText.text = "Zombie Killed: 0";

        if (ammoText != null)
            ammoText.text = "0 / 0";

        if (pickupText != null)
            pickupText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (gunAmmoPanel != null &&
            gunAmmoPanel.activeSelf &&
            gunIconSprites != null &&
            gunIconSprites.Length > 1 &&
            gunIconImage != null)
        {
            animationTimer += Time.deltaTime;

            if (animationTimer >= animationSpeed)
            {
                animationTimer = 0f;
                currentSpriteIndex = (currentSpriteIndex + 1) % gunIconSprites.Length;
                gunIconImage.sprite = gunIconSprites[currentSpriteIndex];
            }
        }

        if (pickupText != null && pickupText.gameObject.activeSelf)
        {
            pickupTimer += Time.deltaTime;
            if (pickupTimer >= pickupTextDuration)
            {
                pickupText.gameObject.SetActive(false);
            }
        }
    }

    // ================= HEALTH =================

    public void SetMaxHealth(int maxHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }

        if (healthText != null)
            healthText.text = $"HP: {maxHealth}";
    }

    public void UpdateHealth(int currentHealth)
    {
        if (healthSlider != null)
            healthSlider.value = currentHealth;

        if (healthText != null)
            healthText.text = $"HP: {currentHealth}";
    }

    // ================= ZOMBIES =================

    public void AddZombieKill()
    {
        zombieKilled++;

        if (zombieKillText != null)
            zombieKillText.text = $"Zombie Killed: {zombieKilled}";
    }

    public int GetZombieKilled()
    {
        return zombieKilled;
    }

    // ================= GUN UI =================

    public void ShowGunIcon()
    {
        if (gunAmmoPanel != null)
            gunAmmoPanel.SetActive(true);

        if (gunIconSprites != null && gunIconSprites.Length > 0 && gunIconImage != null)
        {
            currentSpriteIndex = 0;
            gunIconImage.sprite = gunIconSprites[0];
        }
    }

    public void HideGunIcon()
    {
        if (gunAmmoPanel != null)
            gunAmmoPanel.SetActive(false);
    }

    // 🔹 ORIGINAL METHOD (kept for compatibility)
    public void UpdateAmmo(int currentAmmo)
    {
        if (ammoText != null)
            ammoText.text = currentAmmo.ToString();
    }

    // ✅ MAIN METHOD
    public void UpdateAmmo(int currentMagazine, int reserveAmmo)
    {
        if (ammoText != null)
            ammoText.text = $"{currentMagazine} / {reserveAmmo}";

        if (ammoBulletIcons == null) return;

        for (int i = 0; i < ammoBulletIcons.Length; i++)
        {
            if (ammoBulletIcons[i] == null) continue;

            if (i < currentMagazine)
            {
                ammoBulletIcons[i].sprite = ammoSprite;
                ammoBulletIcons[i].color = Color.white;
            }
            else
            {
                if (emptyAmmoSprite != null)
                {
                    ammoBulletIcons[i].sprite = emptyAmmoSprite;
                    ammoBulletIcons[i].color = Color.white;
                }
                else
                {
                    ammoBulletIcons[i].color = new Color(1f, 1f, 1f, 0.3f);
                }
            }
        }
    }

    // ================= PICKUP FEEDBACK (ADDED ONLY) =================

    public void ShowPickupText(string message)
    {
        if (pickupText == null) return;

        pickupText.text = message;
        pickupText.gameObject.SetActive(true);
        pickupTimer = 0f;
    }
}