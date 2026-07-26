using Unity.InferenceEngine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;
    private bool isFacingRight = true;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private Animator anim;

    [SerializeField] private SpriteRenderer spriteRenderer;

    private float coyoteTime = 0.5f;
    private float coyoteTimeCounter;

    private float jumpBufferTime = 0.5f;
    private float jumpBufferCounter;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;

    public bool isWalked = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();

        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        HandleAnimations();

        if (IsGrounded())
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (GameManager.Instance.levelCompleted || GameManager.Instance.lose)
        {
            jumpForce = 0;
            moveSpeed = 0;
        }
    }

    private void FixedUpdate()
    {
        if(!anim.GetCurrentAnimatorStateInfo(0).IsName("Landing_End"))
        {
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocityY);

            if (moveInput.x > 0 || moveInput.x < 0)
            {
                FlipCheck();
            }
        }
        else
        {             
            rb.linearVelocity = new Vector2(0, rb.linearVelocityY);
        }
    }

    private void OnEnable()
    {
        jumpAction.performed += OnJump;
    }

    private void OnDisable()
    {
        jumpAction.performed -= OnJump;
    }

    private void HandleAnimations()
    {
        anim.SetBool("isJump", rb.linearVelocityY > 0.1f && !IsGrounded());
        anim.SetBool("isGrounded", IsGrounded());
        anim.SetBool("isIdle", Mathf.Abs(moveInput.x) < 0.1f && IsGrounded());
        anim.SetBool("isWalk", Mathf.Abs(moveInput.x) > 0.1f && IsGrounded());

        anim.SetFloat("YVelocity", rb.linearVelocity.y);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (IsGrounded() && coyoteTimeCounter > 0 && jumpBufferCounter > 0 && !anim.GetCurrentAnimatorStateInfo(0).IsName("Landing_End"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
            isWalked = true;
            
            jumpBufferCounter = 0;
        }

        if (context.canceled && rb.linearVelocityY > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * 0.5f);

            coyoteTimeCounter = 0;
        }

        if (context.performed)
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    private void FlipCheck()
    {
        if (moveInput.x > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (moveInput.x < 0 && isFacingRight)
        {
            Flip();
        }

        isWalked = true;
    }

    private void Flip()
    {
        spriteRenderer.flipX = isFacingRight;
        isFacingRight = !isFacingRight;
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }
}