using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    static readonly int IsDeadHash = Animator.StringToHash("isDead");

    [Header("Components")]
    public Animator anim;

    [Header("UI")]
    public Slider healthSlider;

    [Header("Stats")]
    public float maxHealth = 100f;
    public float health;

    [Header("Damage Feedback")]
    [Tooltip("Seconds of invincibility after a hit.")]
    [SerializeField] float iFrameDuration = 0.2f;
    [Tooltip("Minimum time the hit color is shown, even if iFrameDuration is tiny or 0.")]
    [SerializeField] float minFlashTime = 0.1f;
    [SerializeField] Color hitColor = Color.red;

    SpriteRenderer spriteRenderer;
    Color originalColor = Color.white;
    float invincibleUntil;
    float flashUntil;
    bool isFlashing;

    public bool IsDead { get; private set; }

    void Awake()
    {
        health = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;

        UpdateSlider();
    }

    void Update()
    {
        if (isFlashing && Time.time >= flashUntil) EndFlash();
    }

    void OnDisable()
    {
        if (isFlashing) EndFlash();
    }

    public void TakeDamage(float damageAmount)
    {
        if (IsDead || damageAmount <= 0f || Time.time < invincibleUntil) return;

        health = Mathf.Max(health - damageAmount, 0f);
        UpdateSlider();

        invincibleUntil = Time.time + iFrameDuration;
        StartFlash();

        if (health <= 0f) Die();
    }

    void UpdateSlider()
    {
        if (healthSlider == null) return;

        healthSlider.maxValue = maxHealth;
        healthSlider.value = health;
    }

    void StartFlash()
    {
        isFlashing = true;
        flashUntil = Time.time + Mathf.Max(iFrameDuration, minFlashTime);
        SetColor(hitColor);
    }

    void EndFlash()
    {
        isFlashing = false;
        SetColor(originalColor);
    }

    void SetColor(Color color)
    {
        if (spriteRenderer != null) spriteRenderer.color = color;
    }

    void Die()
    {
        IsDead = true;

        if (TryGetComponent(out ZombieMovement zombie)) zombie.Die();

        if (CompareTag("Zombie")) ScoreManager.Instance.AddScore();

        if (anim != null) anim.SetBool(IsDeadHash, true);

        SendToBackground();
        DisableAllMyScripts();
    }

    void SendToBackground()
    {
        if (spriteRenderer == null) return;

        if (OrderForLayer.Instance != null) OrderForLayer.Instance.Unregister(spriteRenderer);
        spriteRenderer.sortingOrder = -30000;
    }

    public void DisableAllMyScripts()
    {
        foreach (MonoBehaviour script in GetComponents<MonoBehaviour>())
        {
            if (script == this) continue;
            if (script is Health) return;

            script.StopAllCoroutines();
            script.enabled = false;
        }

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        foreach (Rigidbody2D rb in GetComponents<Rigidbody2D>())
            rb.simulated = false;
    }
}