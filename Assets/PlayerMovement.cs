using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // 이동하는 속도를 설정하는 변수입니다.
    public float Speed = 5f;
    public InputActionReference moveAction;
    public InputActionReference jumpAction;
    public float JumpForce = 5f;
    public Transform groundCheckPoint;
    public float groundCheckDistance = 0.1f;
    public LayerMask groundLayerMask;
    private Rigidbody2D rigid;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // 입력을 체크하고 가는 방향 앞을 바라보도록 합니다.
    private void Update()
    {
        LookForward();
        // 이동 버튼을 눌렀는가?
        Vector2 moveValue = moveAction.action.ReadValue<Vector2>();
        animator.SetBool("isWalking", moveValue.x != 0f);
        
        // 바닥 위에 서있을때
        if (IsGrounded())
        {
            // 땅 위에 있으면 isJumping = false
            Debug.Log("바닥에 닿았습니다.");
            animator.SetBool("isJumping", false);
            
            // 점프 버튼이 눌렸을때
            if (jumpAction.action.WasPressedThisFrame())
            {
                // 점프!
                Jump();
            }
        }
    }

    // 물리 관련 처리는 대부분 FixedUpdate에서 이루어집니다.
    private void FixedUpdate()
    {
        Vector2 moveValue = moveAction.action.ReadValue<Vector2>();
        rigid.linearVelocityX = moveValue.x * Speed;
    }

    private void LookForward()
    {
        Vector2 moveValue = moveAction.action.ReadValue<Vector2>();
        // 좌우 이동 버튼이 눌렸을때
        if (moveValue.x != 0)
        {
            // 오른쪽이 +, 왼쪽이 - 방향이므로,
            // 왼쪽으로 이동하면 flipX를 true로 설정합니다.
            spriteRenderer.flipX = moveValue.x < 0;
        }
    }

    // 점프하는 메서드로 위를 향해 올라가게 됩니다.
    // AddForce는 주어진 벡터만큼의 힘을 게임 오브젝트에 가하는 메서드입니다.
    // ForceMode2D.Force는 천천히 힘을 가하는 가속도 느낌이라면,
    // ForceMode2D.Impulse는 순간적으로 힘을 빡! 가하도록 합니다.
    // 점프하면 isJumping = true
    public void Jump()
    {
        rigid.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
        // 점프에 대한 애니메이션 설정입니다.
        animator.SetBool("isJumping", true);
    }

    // groundCheckPoint 위치에서 아래로 groundCheckDistance 만큼 Ray를 발사하여,
    // 가장 먼저 부딪히는 groundLayerMask 레이어에 속한 Collider 정보를 가져옵니다.
    private bool IsGrounded()
    {
        Debug.DrawRay(groundCheckPoint.position, Vector2.down * groundCheckDistance, Color.green);
        RaycastHit2D hit = Physics2D.Raycast(groundCheckPoint.position, Vector2.down, groundCheckDistance, groundLayerMask);
        // 부딪힌 Collider가 있으면 (null이 아니라면) Ray가 바닥에 부딪혔다고 볼 수 있겠죠.
        bool hitGround = hit.collider != null;
        // 멈춰 있거나 떨어지고 있어야 진정으로 바닥에 '닿아' 있다고 할 수 있겠죠.
        // 올라가고 있으면 바닥에 닿고 있는게 아니니까요.
        return hitGround && rigid.linearVelocityY <= 0f;
    }
}
