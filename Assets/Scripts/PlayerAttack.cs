using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    // Hashing animator parameters once is faster and avoids typo bugs.
    static readonly int IsAttackingHash = Animator.StringToHash("isAttacking");
    static readonly int DirXHash = Animator.StringToHash("DirX");
    static readonly int DirYHash = Animator.StringToHash("DirY");
    static readonly int SwingHash = Animator.StringToHash("Swing");

    [Header("Player Components")]
    [Space(7)]
    public Animator anim;
    public Animator swingAnim;
    public PlayerMovement playerMovement;
    public LayerMask zombieLayer;

    [Header("Attack Settings")]
    [Space(7)]
    [SerializeField] float attackDamage = 30f;
    [SerializeField] float attackReach = 0.5f;
    [SerializeField] Vector2 attackBoxSize = Vector2.one;
    [Tooltip("Point in the animation (0-1) at which the hit lands.")]
    [SerializeField, Range(0f, 1f)] float hitTiming = 0.5f;
    [SerializeField] float fallbackAttackDuration = 0.5f;

    [Header("Player Objects")]
    [Space(7)]
    public GameObject SwingLine;

    bool isAttacking;

    readonly Collider2D[] hitBuffer = new Collider2D[8];

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && !isAttacking)
            StartCoroutine(MeleeAttack(attackDamage));
    }

    void OnDisable()
    {
        if (!isAttacking) return;

        StopAllCoroutines();
        EndAttack();
    }

    Vector2 AttackCenter => (Vector2)transform.position + GetAttackDirection() * attackReach;

    Vector2 GetAttackDirection()
    {
        Vector2 dir = playerMovement.playerDirection;
        return dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.down;
    }

    void OnDrawGizmos()
    {
        if (playerMovement == null) return;

        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(AttackCenter, attackBoxSize);
    }

    public IEnumerator MeleeAttack(float damage)
    {
        playerMovement.StopMovement();
        isAttacking = true;
        anim.SetBool(IsAttackingHash, true);

        yield return null;

        float attackDuration = anim.GetCurrentAnimatorStateInfo(0).length;
        if (attackDuration <= 0f) attackDuration = fallbackAttackDuration;

        yield return new WaitForSeconds(attackDuration * hitTiming);

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(zombieLayer);
        filter.useTriggers = true;
        int hitCount = Physics2D.OverlapBox(AttackCenter, attackBoxSize, 0f, filter, hitBuffer);
        for (int i = 0; i < hitCount; i++)
        {
            DamageZombie(hitBuffer[i], damage);
        }

        yield return new WaitForSeconds(attackDuration * (1f - hitTiming));

        EndAttack();
    }

    void EndAttack()
    {
        isAttacking = false;
        anim.SetBool(IsAttackingHash, false);
        playerMovement.ResumeMovement();
    }
    public void SwingLineActive()
    {
        if (SwingLine == null) return;

        SwingLine.SetActive(true);

        Vector2 dir = playerMovement.playerDirection;
        swingAnim.SetFloat(DirXHash, dir.x);
        swingAnim.SetFloat(DirYHash, dir.y);
        swingAnim.SetTrigger(SwingHash);
    }

    public void DamageZombie(Collider2D zombieCollider, float damage)
    {
        if (zombieCollider != null && zombieCollider.TryGetComponent(out Health zombieHealth))
        {
            zombieHealth.TakeDamage(damage);
        }
    }

    public void DamageZombie(Collider2D zombieCollider) => DamageZombie(zombieCollider, attackDamage);
}