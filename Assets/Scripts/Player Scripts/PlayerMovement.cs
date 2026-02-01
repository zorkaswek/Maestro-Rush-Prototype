using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float baseMovementSpeed = 5;
    [SerializeField] private Transform groundCheck;

    [Header("Jump Setting")]
    [SerializeField] private float jumpForce = 4f;
    [SerializeField] private float maxJumpTime = 0.5f;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashTime = 0.2f;

    // Movement state
    private float currentMovementSpeed;
    [SerializeField] private float dashCooldown = 1f;
    private Vector2 moveInput = Vector2.zero;
    private Vector3 moveDirection = Vector3.zero;
    private bool isGrounded;
    private float lastJumpTime = 0f;

    // Dash state
    private bool isDashing;
    private float lastDashTime;
    

    // Getters
    public Vector2 MoveInput => moveInput;
    private Vector3 dashDirection = Vector3.zero;
    public bool IsGrounded => isGrounded;
    private WeaponADS weaponADS;

    // Layermasks
    [SerializeField] private LayerMask Ground;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        weaponADS = GetComponentInChildren<WeaponADS>();
        //weaponADS.onADSChanged += ApplyADSSlow; // fix this shit later

        currentMovementSpeed = baseMovementSpeed;

        // REMOVE LATER
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public bool IsDashing => isDashing;
    
    // Component references
    private Rigidbody rb;

    void FixedUpdate()
    {
        CheckGrounded();

        UpdateMovementAndDash();
    }

    private void CheckGrounded()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, Ground);
    }

private void UpdateMovement()
{
    moveDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
    
    float yVelocity = rb.linearVelocity.y;

    if (!isGrounded && yVelocity > 0 && Time.time > lastJumpTime + maxJumpTime)
    {
        yVelocity = 0f; 
    }

    rb.linearVelocity = new Vector3(
        moveDirection.x * currentMovementSpeed, 
        yVelocity, 
        moveDirection.z * currentMovementSpeed
    );
}

    private void ApplyADSSlow(bool isADSing)
    {
        currentMovementSpeed = isADSing ? baseMovementSpeed / 2 : baseMovementSpeed;
    }

    private void UpdateMovementAndDash()
    {
        if (isDashing) ApplyDashPhysics();
        else UpdateMovement();
    }

    public void JumpPlayer(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            lastJumpTime = Time.time;
            Vector3 jumpVector = new Vector3(0, jumpForce, 0);
            rb.AddForce(jumpVector, ForceMode.Impulse);
        }
    }

    public void MovePlayer(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void ApplyDashPhysics()
    {
        rb.linearVelocity = dashDirection * dashSpeed;
    }

    public void DashPlayer(InputAction.CallbackContext context)
    {
        if (context.performed && !isDashing && Time.time >= lastDashTime + dashCooldown)
        {
            StartCoroutine(DashRoutine());
        }
    }

    private void OnDestroy()
    {
        if (weaponADS != null)
        {
            weaponADS.onADSChanged -= ApplyADSSlow;
        }
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        lastDashTime = Time.time;

        // If no input, just dash forward
        if (moveInput == Vector2.zero) dashDirection = transform.forward;
        // Else dash in direction of input
        else dashDirection = (transform.right * moveInput.x + transform.forward * moveInput.y).normalized;

        yield return new WaitForSeconds(dashTime);

        isDashing = false;

        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
    }

    public void KnockBackPlayer(Vector3 knockBackDirection, float force)
    {
        rb.AddForce(knockBackDirection * force, ForceMode.Impulse);
    }

    public void SetMouseSensitivity(float newSensitivity)
    {
        CameraFollow cameraFollow = GetComponentInChildren<CameraFollow>();
        if (cameraFollow != null)
        {
            cameraFollow.UpdateMouseSensitivity(newSensitivity);
        }
    }
}
