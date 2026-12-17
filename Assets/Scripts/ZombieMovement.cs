using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieMovement : MonoBehaviour
{
    static readonly int IsMovingHash = Animator.StringToHash("isMoving");
    static readonly int MoveXHash = Animator.StringToHash("moveX");
    static readonly int MoveYHash = Animator.StringToHash("moveY");

    [Header("Zombie Components")]
    public Animator zombieAnim;
    public ZombieAttack zombieAttack;
    [Tooltip("Leave empty to find the object tagged 'Player' automatically.")]
    public Transform player;

    [Header("Zombie Stats")]
    [SerializeField] float moveSpeed = 1f;
    [Tooltip("How close the zombie gets before it stops (and punches).")]
    [SerializeField] float stopDistance = 0.3f;
    [Tooltip("Seconds between path updates.")]
    [SerializeField] float repathInterval = 0.2f;

    public bool IsDead { get; private set; }

    NavMeshAgent agent;
    float repathTimer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    void Start()
    {
        agent.speed = moveSpeed;
        agent.stoppingDistance = stopDistance;

        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (OrderForLayer.Instance != null)
            OrderForLayer.Instance.Register(GetComponentInChildren<SpriteRenderer>());
    }

    void Update()
    {
        if (!agent.isOnNavMesh) return;

        bool punching = zombieAttack != null && zombieAttack.isPunching;

        if (player == null || punching) StopAgent();
        else Chase();

        UpdateAnimation();
    }

    void Chase()
    {
        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            agent.SetDestination(player.position);
            repathTimer = repathInterval;
        }

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= stopDistance + 0.1f && zombieAttack != null)
            zombieAttack.ZombiePunch(player.gameObject);
    }

    void StopAgent()
    {
        agent.ResetPath();
        agent.velocity = Vector2.zero;
    }

    void UpdateAnimation()
    {
        Vector2 vel = agent.velocity;
        bool moving = vel.sqrMagnitude > 0.01f;
        zombieAnim.SetBool(IsMovingHash, moving);
        if (!moving) return;

        Vector2 dir = vel.normalized;
        zombieAnim.SetFloat(MoveXHash, dir.x);
        zombieAnim.SetFloat(MoveYHash, dir.y);
    }

    public void Die()
    {
        if (IsDead) return;
        IsDead = true;

        if (agent.isOnNavMesh) StopAgent();
        agent.enabled = false;

        zombieAnim.SetBool(IsMovingHash, false);
        enabled = false;
    }
}