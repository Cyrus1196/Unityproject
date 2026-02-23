using UnityEngine;

public class ZombieAI : MonoBehaviour, IDamageable
{
    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Ranges")]
    [SerializeField] private float chaseRange = 5f;
    [SerializeField] private float attackRange = 1.2f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;

    [Header("Combat")]
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private int maxHealth = 3;

    [Header("Death")]
    [SerializeField] private float destroyDelay = 1.2f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip walkClip;
    [SerializeField] private AudioClip attackClip;
    [SerializeField] private AudioClip deathClip;

    private Animator animator;
    private Rigidbody2D rb;
    private Collider2D col;

    private int currentHealth;
    private bool canAttack = true;
    private bool isWalkingAudio = false;
    private bool isDead = false;

    private Vector2 moveDir;

    public bool IsDead => isDead;

    private PlayerController playerController;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        if (!audioSource)
            audioSource = GetComponent<AudioSource>();

        currentHealth = maxHealth;

        // Auto-find player
        if (!player)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }

        if (player)
            playerController = player.GetComponent<PlayerController>();
    }

    void Update()
    {
        if (isDead || !player)
        {
            StopWalkAudio();
            moveDir = Vector2.zero;
            animator.SetBool("isWalking", false);
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        // ❌ Outside chase radius
        if (distance > chaseRange)
        {
            moveDir = Vector2.zero;
            animator.SetBool("isWalking", false);
            StopWalkAudio();
            return;
        }

        // ✅ Chase player
        moveDir = (player.position - transform.position).normalized;
        animator.SetBool("isWalking", true);
        PlayWalkAudio();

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
        StopWalkAudio();

        if (audioSource && attackClip)
            audioSource.PlayOneShot(attackClip);

        Invoke(nameof(ResetAttack), attackCooldown);
    }

    void ResetAttack()
    {
        canAttack = true;
    }

    // 🎯 Animation Event
    public void DealDamage()
    {
        if (isDead || !playerController) return;

        if (Vector2.Distance(transform.position, player.position) <= attackRange + 0.2f)
            playerController.TakeDamage(attackDamage);
    }

    // 💥 Player damages zombie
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

        StopWalkAudio();
        rb.linearVelocity = Vector2.zero;

        if (col) col.enabled = false;
        animator.SetBool("isDead", true);

        if (audioSource && deathClip)
            audioSource.PlayOneShot(deathClip);

        if (playerController)
            playerController.RegisterZombieKill();

        Invoke(nameof(DestroySelf), destroyDelay);
    }

    void DestroySelf()
    {
        Destroy(gameObject);
    }

    // 🔊 Walk audio
    void PlayWalkAudio()
    {
        if (!audioSource || !walkClip) return;

        if (!isWalkingAudio)
        {
            audioSource.clip = walkClip;
            audioSource.loop = true;
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.Play();
            isWalkingAudio = true;
        }
    }

    void StopWalkAudio()
    {
        if (!audioSource) return;

        if (isWalkingAudio)
        {
            audioSource.Stop();
            isWalkingAudio = false;
        }
    }

    // 🟡🔴 GIZMOS — Chase & Attack Radius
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
