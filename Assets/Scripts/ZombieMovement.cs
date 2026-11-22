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
    public Transform player;

    [Header("Zombie Stats")]
    [SerializeField] float moveSpeed = 1f;
    [SerializeField] float stopDistance = 0.3f;
    [SerializeField] float repathInterval = 0.2f;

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

        var sr = GetComponentInChildren<SpriteRenderer>();

        if (OrderForLayer.Instance != null)
            OrderForLayer.Instance.Register(sr);
    }

    void Update()
    {
        if (!agent.isOnNavMesh) return;

        bool punching = zombieAttack != null && zombieAttack.isPunching;

        if (player == null || punching)
        {
            agent.ResetPath();
            agent.velocity = Vector2.zero;
        }
        else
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

        UpdateAnimation();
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
}