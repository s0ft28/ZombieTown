using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    static readonly int MoveXHash = Animator.StringToHash("MoveX");
    static readonly int MoveYHash = Animator.StringToHash("MoveY");
    static readonly int IsMovingHash = Animator.StringToHash("isMoving");

    [Header("Player Components")]
    [Space(7)]
    public Animator anim;
    public Rigidbody2D rb;

    [Header("Player Stats")]
    [Space(7)]
    public float moveSpeed = 5f;
    public bool canMove = true;
    public Vector2 playerDirection = Vector2.down;
    public float MoveX;
    public float MoveY;

    Vector2 moveInput;

    void Update()
    {
        MoveX = Input.GetAxisRaw("Horizontal");
        MoveY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(MoveX, MoveY).normalized;

        bool isMoving = canMove && moveInput != Vector2.zero;

        if (isMoving)
        {
            playerDirection = moveInput;
            anim.SetFloat(MoveXHash, moveInput.x);
            anim.SetFloat(MoveYHash, moveInput.y);
        }

        anim.SetBool(IsMovingHash, isMoving);
    }

    void FixedUpdate()
    {
        if (!canMove || moveInput == Vector2.zero) return;

        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    public void StopMovement()
    {
        canMove = false;
    }

    public void ResumeMovement()
    {
        canMove = true;
    }
}