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

    private float coyoteTime = 0.5f;
    private float coyoteTimeCounter;

    private float jumpBufferTime = 0.5f;
    private float jumpBufferCounter;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;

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
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocityY);

        if (moveInput.x > 0 || moveInput.x < 0)
        {
            FlipCheck();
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
        anim.SetBool("isJump", rb.linearVelocityY > 0.1f);
        anim.SetBool("isGrounded", IsGrounded());
        anim.SetBool("isIdle", Mathf.Abs(moveInput.x) < 0.1f && IsGrounded());
        anim.SetBool("isWalk", Mathf.Abs(moveInput.x) > 0.1f && IsGrounded());

        anim.SetFloat("YVelocity", rb.linearVelocity.y);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (IsGrounded() && coyoteTimeCounter > 0 && jumpBufferCounter > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
            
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
    }

    private void Flip()
    {
        if (isFacingRight)
        {
            Vector3 rotator = new Vector3(transform.rotation.x, 180, transform.rotation.z);
            transform.rotation = Quaternion.Euler(rotator);
            isFacingRight = !isFacingRight;
        }
        else
        {
            Vector3 rotator = new Vector3(transform.rotation.x, 0f, transform.rotation.z);
            transform.rotation = Quaternion.Euler(rotator);
            isFacingRight = !isFacingRight;
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }
}