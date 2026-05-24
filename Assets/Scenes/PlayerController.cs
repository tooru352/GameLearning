using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 10f;
    [SerializeField] float dashSpeed = 15f;
    [SerializeField] float dashDuration = 0.2f;
    [SerializeField] float dashCooldown = 1f;
    
    [Header("Advanced Movement")]
    [SerializeField] bool canDoubleJump = true;
    [SerializeField] bool canWallJump = true;
    [SerializeField] bool canDash = true;
    [SerializeField] float wallSlideSpeed = 2f;
    [SerializeField] float wallJumpForce = 8f;
    [SerializeField] Vector2 wallJumpDirection = new Vector2(1, 1.5f);
    
    [Header("Ground Check")]
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.2f;
    [SerializeField] LayerMask groundLayer;
    
    [Header("Wall Check")]
    [SerializeField] Transform wallCheck;
    [SerializeField] float wallCheckDistance = 0.3f;
    
    [Header("Coyote Time")]
    [SerializeField] float coyoteTime = 0.2f;
    [SerializeField] float jumpBufferTime = 0.2f;
    
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isTouchingWall;
    private bool isWallSliding;
    private float moveInput;
    private bool jumpPressed;
    private bool dashPressed;
    
    private bool hasDoubleJump;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private bool isDashing;
    private float dashTimeLeft;
    private float dashCooldownTimer;
    private int wallJumpDirection = 1;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        // Check if grounded
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        
        // Check if touching wall
        if (wallCheck != null)
        {
            isTouchingWall = Physics2D.Raycast(wallCheck.position, Vector2.right * transform.localScale.x, wallCheckDistance, groundLayer);
        }
        
        // Wall sliding
        if (canWallJump && isTouchingWall && !isGrounded && rb.velocity.y < 0)
        {
            isWallSliding = true;
        }
        else
        {
            isWallSliding = false;
        }
        
        // Coyote time
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            hasDoubleJump = true;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }
        
        // Jump buffer
        if (jumpPressed)
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }
        
        // Dash cooldown
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
        
        // Get input
        GetInput();
        
        // Flip sprite based on direction (not while dashing)
        if (!isDashing && moveInput != 0)
        {
            if (moveInput > 0)
                transform.localScale = new Vector3(1, 1, 1);
            else if (moveInput < 0)
                transform.localScale = new Vector3(-1, 1, 1);
        }
    }
    
    void FixedUpdate()
    {
        // Dash
        if (isDashing)
        {
            dashTimeLeft -= Time.fixedDeltaTime;
            if (dashTimeLeft <= 0)
            {
                isDashing = false;
            }
            return; // Skip other movement while dashing
        }
        
        // Wall sliding
        if (isWallSliding)
        {
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -wallSlideSpeed, float.MaxValue));
        }
        
        // Move player
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        
        // Jump with coyote time and jump buffer
        if (jumpBufferCounter > 0 && coyoteTimeCounter > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpBufferCounter = 0;
        }
        // Double jump
        else if (canDoubleJump && jumpPressed && !isGrounded && hasDoubleJump && !isWallSliding)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            hasDoubleJump = false;
            jumpPressed = false;
        }
        // Wall jump
        else if (canWallJump && jumpPressed && isWallSliding)
        {
            wallJumpDirection = -Mathf.RoundToInt(transform.localScale.x);
            rb.velocity = new Vector2(wallJumpDirection * wallJumpDirection.x * wallJumpForce, wallJumpDirection.y * wallJumpForce);
            hasDoubleJump = true;
            jumpPressed = false;
        }
        
        // Dash
        if (canDash && dashPressed && dashCooldownTimer <= 0)
        {
            isDashing = true;
            dashTimeLeft = dashDuration;
            dashCooldownTimer = dashCooldown;
            
            float dashDirection = transform.localScale.x;
            rb.velocity = new Vector2(dashDirection * dashSpeed, 0);
            dashPressed = false;
        }
        
        jumpPressed = false;
    }
    
    void GetInput()
    {
        moveInput = 0f;
        
        if (Gamepad.current != null)
        {
            moveInput = Gamepad.current.leftStick.x.ReadValue();
            if (Gamepad.current.buttonSouth.wasPressedThisFrame)
                jumpPressed = true;
            if (Gamepad.current.buttonEast.wasPressedThisFrame)
                dashPressed = true;
        }
        else if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                moveInput = -1f;
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                moveInput = 1f;
                
            if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
                jumpPressed = true;
                
            if (Keyboard.current.leftShiftKey.wasPressedThisFrame || Keyboard.current.rightShiftKey.wasPressedThisFrame)
                dashPressed = true;
        }
    }
    
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
        
        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + Vector3.right * wallCheckDistance * transform.localScale.x);
        }
    }
}
