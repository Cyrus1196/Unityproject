using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Health")]
    public int maxHealth = 100;
    private int currentHealth;
    public PlayerUI ui;
    public GameOverUI gameOverUI;

    [Header("Combat - Melee")]
    public int attackDamage = 1;
    public float attackRange = 1.3f;
    public LayerMask enemyLayer;
    public float attackCooldown = 0.25f;

    [Header("Combat - Gun")]
    public bool hasGun = false;
    public int killsToUnlockGun = 8;
    public float gunRange = 6f;
    public int gunDamage = 2;
    public GameObject gunVisual;
    public AudioClip gunShotClip;
    public float gunCooldown = 0.3f;

    [Header("Ammo System")]
    public int maxAmmo = 30;
    public int magazineSize = 5;
    private int currentAmmo = 0;       // reserve ammo
    private int currentMagazine = 0;   // bullets in gun

    [Header("Progression")]
    [SerializeField] private int zombieKillCount = 0;
    public int ZombieKillCount => zombieKillCount;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip attackClip;

    private Rigidbody2D rb;
    private Animator anim;

    private float moveX, moveY;
    private bool isAttacking, isDead;

    private const int BAT = 1;
    private const int CROWBAR = 2;
    private const int GUN = 3;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        currentHealth = maxHealth;
        if (ui) ui.SetMaxHealth(maxHealth);

        if (gunVisual)
            gunVisual.SetActive(false);
    }

    void Update()
    {
        if (isDead) return;

        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");

        anim.SetFloat("Speed", Mathf.Abs(moveX) + Mathf.Abs(moveY));

        if (moveX != 0)
            transform.localScale = new Vector3(Mathf.Sign(moveX), 1f, 1f);

        if (Input.GetKeyDown(KeyCode.J))
            StartAttack(BAT);

        if (Input.GetKeyDown(KeyCode.K))
            StartAttack(CROWBAR);

        if (hasGun && Input.GetKeyDown(KeyCode.L))
        {
            if (currentMagazine > 0)
                StartAttack(GUN);
            else if (currentAmmo > 0)
                Reload();
            else
                Debug.Log("Out of ammo!");
        }

        if (hasGun && Input.GetKeyDown(KeyCode.R))
            Reload();
    }

    void FixedUpdate()
    {
        if (isDead || isAttacking) return;
        rb.linearVelocity = new Vector2(moveX, moveY).normalized * moveSpeed;
    }

    void StartAttack(int attackType)
    {
        if (isAttacking) return;

        isAttacking = true;
        anim.SetInteger("AttackType", attackType);
        anim.SetTrigger("Attack");

        float cooldown = (attackType == GUN) ? gunCooldown : attackCooldown;
        Invoke(nameof(EndAttack), cooldown);
    }

    void EndAttack()
    {
        isAttacking = false;
    }

    void Reload()
    {
        if (currentAmmo <= 0 || currentMagazine >= magazineSize)
        {
            Debug.Log("Cannot reload!");
            return;
        }

        int bulletsNeeded = magazineSize - currentMagazine;
        int bulletsToReload = Mathf.Min(bulletsNeeded, currentAmmo);

        currentMagazine += bulletsToReload;
        currentAmmo -= bulletsToReload;

        if (ui)
            ui.UpdateAmmo(currentMagazine, currentAmmo);
    }

    public void PlayOneShot()
    {
        if (audioSource && attackClip)
            audioSource.PlayOneShot(attackClip);
    }

    public void DealDamageToEnemy()
    {
        Vector2 attackPos = (Vector2)transform.position + Vector2.right * transform.localScale.x;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPos, attackRange, enemyLayer);

        foreach (Collider2D hit in hits)
        {
            IDamageable dmg = hit.GetComponent<IDamageable>();
            if (dmg != null && !dmg.IsDead)
                dmg.TakeDamage(attackDamage);
        }
    }

    public void ShootGun()
    {
        if (currentMagazine <= 0)
        {
            Debug.Log("Magazine empty!");
            return;
        }

        currentMagazine--;

        if (ui)
            ui.UpdateAmmo(currentMagazine, currentAmmo);

        Vector2 dir = Vector2.right * transform.localScale.x;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, gunRange, enemyLayer);

        if (audioSource && gunShotClip)
            audioSource.PlayOneShot(gunShotClip);

        if (hit.collider != null)
        {
            IDamageable dmg = hit.collider.GetComponent<IDamageable>();
            if (dmg != null && !dmg.IsDead)
                dmg.TakeDamage(gunDamage);
        }
    }

    // ✅ ZOMBIE KILL REGISTRATION
    public void RegisterZombieKill()
    {
        zombieKillCount++;

        if (ui)
            ui.AddZombieKill();
    }

    // ✅ Called by GunPickup
    public void EnableGun()
    {
        hasGun = true;
        currentAmmo = maxAmmo - magazineSize;
        currentMagazine = magazineSize;

        if (gunVisual)
            gunVisual.SetActive(true);

        if (ui)
        {
            ui.ShowGunIcon();
            ui.UpdateAmmo(currentMagazine, currentAmmo);
        }
    }

    // ================= LOOT SUPPORT (ADDED ONLY) =================

    // 🔫 Ammo pickup
    public void AddAmmo(int amount)
    {
        currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);

        if (ui)
            ui.UpdateAmmo(currentMagazine, currentAmmo);
    }

    // 🩸 Healing pickup (medkit / bandage)
    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        if (ui)
            ui.UpdateHealth(currentHealth);
    }

    // Helper for pickups
    public bool IsHealthFull()
    {
        return currentHealth >= maxHealth;
    }

    // ================= DAMAGE =================

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (ui) ui.UpdateHealth(currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;

        if (gameOverUI)
            gameOverUI.ShowGameOver();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (hasGun)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(
                transform.position,
                transform.position + Vector3.right * transform.localScale.x * gunRange
            );
        }
    }
}