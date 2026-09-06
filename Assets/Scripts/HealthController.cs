using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class HealthController : MonoBehaviour
{
    public static int currentHearts;
    // event to notify game manager on death
    public static event Action OnPlayerDeath;
    public static event Action OnHealthChanged;

    private float iframesDuration = 1f;
    private int numOfFlashes = 5;
    private bool isDamaged = false;
    private float knockbackForce = 3f;
    private float knockbackDuration = 0.2f;
    private SpriteRenderer rendrer;
    private CinemachineImpulseSource impulseSource;
    private Rigidbody2D rb;
    private PlayerMovement playerMovement;

    private void OnEnable()
    {
        Enemy.OnPlayerDamaged += takeDamage;
    }

    private void OnDisable()
    {
        Enemy.OnPlayerDamaged -= takeDamage;
    }

    void Awake()
    {
        currentHearts = 3;
    }

    void Start()
    {
        rendrer = GetComponent<SpriteRenderer>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();

    }

    public void takeDamage(Transform attacker)
    {
        if (isDamaged) return;

        currentHearts--;

        if (currentHearts == 0)
        {
            PlayerDeath();
            return;
        }

        OnHealthChanged?.Invoke();
        StartCoroutine(invurnerability());

        // Apply Knockback
        if (attacker != null && rb != null)
        {
            Vector2 hitDirection = (transform.position - attacker.position).normalized;
            StartCoroutine(ApplyKnockback(hitDirection));
        }

        if (impulseSource != null && CinemachineShakeManager.Instance != null)
        {
            CinemachineShakeManager.Instance.CameraShake(impulseSource);
        }

    }

    private void PlayerDeath()
    {
        playerMovement.enabled = false;
        playerMovement.animator.SetBool("isDead", true);
    }

    // Called directly by the Animator Event on the last frame

    public void OnDeathAnimationComplete()
    {
        OnPlayerDeath?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.name.Contains("Flames") ||
            collision.gameObject.name.Contains("Arrows")) && !isDamaged)
        {
            takeDamage(collision.transform);
        }
    }

    private IEnumerator ApplyKnockback(Vector2 direction)
    {
        playerMovement.enabled = false; //disable player movement
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);
        playerMovement.enabled = true;
    }

    private IEnumerator invurnerability()
    {
        isDamaged = true;
        Physics2D.IgnoreLayerCollision(12, 6, true);
        for (int i = 0; i < numOfFlashes; i++)
        { 
            rendrer.color = new Color(1, 0, 0, 0.5f);
            yield return new WaitForSeconds(iframesDuration /(numOfFlashes * 2));
            rendrer.color = Color.white;
            yield return new WaitForSeconds(iframesDuration / (numOfFlashes * 2));
        }
        Physics2D.IgnoreLayerCollision(12, 6, false);
        isDamaged = false ;
    }
}
