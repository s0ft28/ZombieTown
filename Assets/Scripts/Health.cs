using UnityEngine;
using UnityEngine.UI; // NEW

public class Health : MonoBehaviour
{
    static readonly int IsDeadHash = Animator.StringToHash("isDead");

    [Header("Components")]
    [Space(7)]
    public Animator anim;

    [Header("UI (optional)")]
    [Space(7)]
    public Slider healthSlider;

    [Header("Stats")]
    [Space(7)]
    public float maxHealth = 100f;
    public float health;

    [Header("Damage Feedback")]
    [Space(7)]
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

    void Die()
    {
        IsDead = true;

        if (anim != null) anim.SetBool(IsDeadHash, true);
        DisableAllMyScripts();
    }

    public void DisableAllMyScripts()
    {
        foreach (MonoBehaviour script in GetComponents<MonoBehaviour>())
        {
            if (script != this) script.enabled = false;
        }

        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.enabled = false;
        }
    }

    void SetColor(Color color)
    {
        if (spriteRenderer != null) spriteRenderer.color = color;
    }
}