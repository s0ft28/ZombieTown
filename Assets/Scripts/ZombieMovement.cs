using UnityEngine;

public class ZombieMovement : MonoBehaviour
{
    static readonly int IsMovingHash = Animator.StringToHash("isMoving");
    static readonly int MoveXHash = Animator.StringToHash("moveX");
    static readonly int MoveYHash = Animator.StringToHash("moveY");

    [Header("Zombie Components")]
    [Space(7)]
    public Animator zombieAnim;
    public ZombieAttack zombieAttack;
    public LayerMask playerLayer;

    [Header("Zombie Stats")]
    [Space(7)]
    public Vector2 moveMargin;
    public float detectionRange;
    [SerializeField] float moveSpeed = 1f;
    [Tooltip("How close the zombie gets before it stops (and punches).")]
    [SerializeField] float stopDistance = 0.3f;
    [Tooltip("Seconds the zombie idles before picking a new patrol point.")]
    [SerializeField] float patrolWaitTime = 1f;

    Vector2 spawnPos;
    Vector2 targetPos;
    bool isMoving;
    float timer;

    void Start()
    {
        spawnPos = transform.position;
        timer = patrolWaitTime;
    }

    void Update()
    {
        // 1. Mid-punch: stand still.
        if (zombieAttack != null && zombieAttack.isPunching)
        {
            zombieAnim.SetBool(IsMovingHash, false);
            return;
        }

        Vector2 currentPos = transform.position;
        Collider2D detected = Physics2D.OverlapCircle(currentPos, detectionRange, playerLayer);

        if (detected != null) ChasePlayer(detected, currentPos);   // 2. Player in range
        else if (isMoving) GoToLastTarget(currentPos);             // 3. Lost player: head to last known spot
        else Patrol();                                             // 4. Idle / wander
    }

    void ChasePlayer(Collider2D player, Vector2 currentPos)
    {
        targetPos = player.transform.position;

        if (Vector2.Distance(currentPos, targetPos) < stopDistance)
        {
            if (zombieAttack != null) zombieAttack.ZombiePunch(player.gameObject); // ignores the call if already punching
            StopMoving();
            timer = patrolWaitTime;
        }
        else
        {
            isMoving = true;
            MoveZombie(targetPos, currentPos);
        }
    }

    void GoToLastTarget(Vector2 currentPos)
    {
        if (Vector2.Distance(currentPos, targetPos) < stopDistance) StopMoving();
        else MoveZombie(targetPos, currentPos);
    }

    void Patrol()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        ChooseNewPatrolPoint();
        timer = patrolWaitTime;
    }

    void ChooseNewPatrolPoint()
    {
        float randomX = Random.Range(spawnPos.x - moveMargin.x * 0.5f, spawnPos.x + moveMargin.x * 0.5f);
        float randomY = Random.Range(spawnPos.y - moveMargin.y * 0.5f, spawnPos.y + moveMargin.y * 0.5f);

        targetPos = new Vector2(randomX, randomY);
        isMoving = true;
    }

    void StopMoving()
    {
        isMoving = false;
        zombieAnim.SetBool(IsMovingHash, false);
    }

    void MoveZombie(Vector2 target, Vector2 currentPos)
    {
        zombieAnim.SetBool(IsMovingHash, true);
        zombieAnim.SetFloat(MoveXHash, target.x - currentPos.x);
        zombieAnim.SetFloat(MoveYHash, target.y - currentPos.y);

        transform.position = Vector2.MoveTowards(currentPos, target, moveSpeed * Time.deltaTime);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector2 areaCenter = Application.isPlaying ? spawnPos : (Vector2)transform.position;
        Gizmos.DrawWireCube(areaCenter, new Vector3(moveMargin.x, moveMargin.y, 0f));

        Gizmos.color = new Color(1f, 0.5f, 0f); // orange
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}