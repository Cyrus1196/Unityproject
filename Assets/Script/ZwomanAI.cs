using UnityEngine;

public class ZwomanAI : MonoBehaviour, IDamageable
{
    [Header("References")]
    public Transform player;

    [Header("Detection")]
    public float chaseRange = 6f;
    public float attackRange = 1.4f;

    [Header("Movement")]
    public float moveSpeed = 2.5f;

    [Header("Combat")]
    public float attackCooldown = 1.0f;
    public int attackDamage = 15;
    public int maxHealth = 5;

    [Header("Death")]
    public float destroyDelay = 1.2f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip walkClip;
    public AudioClip attackClip;
    public AudioClip deathClip;

    private Animator animator;
    private Rigidbody2D rb;
    private Collider2D col;

    // 🔽 ADDED (Loot Drop)
    private LootDrop lootDrop;

    private int currentHealth;
    private bool canAttack = true;
    private bool isDead = false;
    private bool isWalking = false;

    private Vector2 moveDir;

    // ✅ REQUIRED BY IDamageable
    public bool IsDead => isDead;

    // ✅ Player controller reference (for kill count)
    private PlayerController playerController;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        // 🔽 ADDED
        lootDrop = GetComponent<LootDrop>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        currentHealth = maxHealth;

        // Auto-find player
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;
        }

        if (player != null)
            playerController = player.GetComponent<PlayerController>();
    }

    void Update()
    {
        if (isDead || player == null)
        {
            StopWalkSound();
            moveDir = Vector2.zero;
            animator.SetBool("isWalking", false);
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        // Outside chase radius
        if (distance > chaseRange)
        {
            StopWalkSound();
            moveDir = Vector2.zero;
            animator.SetBool("isWalking", false);
            return;
        }

        // Chase
        moveDir = (player.position - transform.position).normalized;
        animator.SetBool("isWalking", true);
        PlayWalkSound();

        // Flip sprite
        if (moveDir.x != 0)
            transform.localScale = new Vector3(Mathf.Sign(moveDir.x), 1f, 1f);

        // Attack
        if (distance <= attackRange && canAttack)
            Attack();
    }

    void FixedUpdate()
    {
        if (isDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = moveDir * moveSpeed;
    }

    void Attack()
    {
        canAttack = false;
        animator.SetTrigger("Attack");
        PlayOneShot(attackClip);
        Invoke(nameof(ResetAttack), attackCooldown);
    }

    void ResetAttack()
    {
        canAttack = true;
    }

    // 🎯 Animation Event
    public void DealDamage()
    {
        if (isDead || player == null) return;

        if (Vector2.Distance(transform.position, player.position) <= attackRange + 0.2f)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null)
                pc.TakeDamage(attackDamage);
        }
    }

    // 💥 Player damages Zwoman
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
            Die();
        else
            animator.SetTrigger("Hurt");
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        // 🎁 ADDED — DROP LOOT
        if (lootDrop != null)
            lootDrop.DropLoot();

        StopWalkSound();
        PlayOneShot(deathClip);

        rb.linearVelocity = Vector2.zero;
        if (col != null) col.enabled = false;

        animator.SetBool("isDead", true);

        // Register kill
        if (playerController != null)
            playerController.RegisterZombieKill();

        Invoke(nameof(DestroySelf), destroyDelay);
    }

    void DestroySelf()
    {
        Destroy(gameObject);
    }

    // 🔊 Walk audio
    void PlayWalkSound()
    {
        if (audioSource == null || walkClip == null) return;

        if (!isWalking)
        {
            audioSource.clip = walkClip;
            audioSource.loop = true;
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.Play();
            isWalking = true;
        }
    }

    void StopWalkSound()
    {
        if (audioSource == null) return;

        if (isWalking)
        {
            audioSource.Stop();
            isWalking = false;
        }
    }

    void PlayOneShot(AudioClip clip)
    {
        if (audioSource == null || clip == null) return;
        audioSource.PlayOneShot(clip);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; // Chase range
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.red; // Attack range
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
#endif
}