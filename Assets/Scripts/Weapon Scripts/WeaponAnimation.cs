using UnityEngine;
/// <summary>
/// Handles weapon animations
/// </summary>
public class WeaponAnimation : MonoBehaviour
{
    [Header("External references")]
    [SerializeField] private Animator animator;
    [SerializeField] private Weapon weapon;

    [Header("Enable sway and bobbing")]
    public bool swayPositionEnable = true;
    public bool swayRotationEnable = true;
    public bool bobPositionEnable = true;
    public bool bobRotationEnable = true;

    [Header("External References")]
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private Camera cam;
    
    private Vector2 lookInput;
    private Vector2 walkInput;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private PlayerMovement playerMovement;
    private CameraFollow cameraFollow;

    void Start()
    {
        playerMovement = playerRigidbody.GetComponent<PlayerMovement>();
        cameraFollow = cam.GetComponent<CameraFollow>();

        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }

    private void OnEnable()
    {
        weapon.OnReloadStarted += HandleReloadStarted;
        weapon.OnReloadFinished += HandleReloadFinished;
        weapon.OnShotFired += HandleShoot;
    }

    private void OnDisable()
    {
        weapon.OnReloadStarted -= HandleReloadStarted;
        weapon.OnReloadFinished -= HandleReloadFinished;
        weapon.OnShotFired -= HandleShoot;
    }

    private void HandleReloadStarted()
    {
        animator.SetBool("Reloading", true);
    }

    private void HandleReloadFinished()
    {
        animator.SetBool("Reloading", false);
    }
    private void HandleShoot()
    {
        animator.SetTrigger("Shoot");
    }

    void Update()
    {
        GetInput();

        if (weapon.IsADSing) return;
        if (playerMovement.IsDashing) return;

        SwayOffset();
        SwayRotation();
        UpdateSpeedCurve();
        BobOffset();
        BobRotation();
        CompositePositionRotation();
    }

    void GetInput()
    {
        walkInput = playerMovement.MoveInput;
        lookInput = cameraFollow.MouseInput;
    }

    [Header("Sway")]
    public float step = 0.03f;
    public float maxStepDistance = 0.1f;
    private Vector3 swayPos;
    // calculate position offset based on mouse input
    private void SwayOffset()
    {
        if (!swayPositionEnable) { swayPos = Vector3.zero; return; }
        Vector3 invertLook = lookInput * -step;
        invertLook.x = Mathf.Clamp(invertLook.x, -maxStepDistance, maxStepDistance);
        invertLook.y = Mathf.Clamp(invertLook.y, -maxStepDistance, maxStepDistance);
        swayPos = invertLook;
    }

    [Header("Sway Rotation")]
    public float rotationStep = 4f;
    public float maxRotationStep = 5f;
    Vector3 swayEulerRot;
    // calculate rotation based on mouse input
    private void SwayRotation()
    {
        if (!swayRotationEnable) { swayEulerRot = Vector3.zero; return; }
        Vector3 invertLook = lookInput * -rotationStep;
        invertLook.x = Mathf.Clamp(invertLook.x, -maxRotationStep, maxRotationStep);
        invertLook.y = Mathf.Clamp(invertLook.y, -maxRotationStep, maxRotationStep);

        swayEulerRot = new Vector3(invertLook.y, invertLook.x, invertLook.x);
    }

    [Header("Speed Curve")]
    public float speedCurve;
    public float speedFrequency = 1f;
    float curveSin { get => Mathf.Sin(speedCurve); }
    float curveCos { get => Mathf.Cos(speedCurve); }
    // used to generate the sin and cos waves, for continuous oscillations 
    private void UpdateSpeedCurve()
    {
        float velocityFactor = playerMovement.IsGrounded ? playerRigidbody.linearVelocity.magnitude : 1f; // increase wave frequency relative to player velocity
        speedCurve += Time.deltaTime * (velocityFactor + 0.01f) * speedFrequency;
    }

    [Header("Bob")]
    public Vector3 travelLimit = Vector3.one * 0.025f; // limit weapon leaning opposite to strafe direction
    public Vector3 bobLimit = Vector3.one * 0.02f; // maximum amplitude of sin/cos wave
    private Vector3 bobPos;
    private void BobOffset()
    {
        if (!bobPositionEnable) { bobPos = Vector3.zero; return; }
        // x-axis: side-to-side bob (only when grounded), and lean opposite to strafe direction 
        bobPos.x = (curveCos * bobLimit.x * (playerMovement.IsGrounded ? 1 : 0)) - (walkInput.x * travelLimit.x);
        // y-axis: up/down bob, and shift opposite direction when ascending or descending
        bobPos.y = (curveSin * bobLimit.y) - (playerRigidbody.linearVelocity.y * travelLimit.y);
        // z-axis: forward/backward movement opposite of player
        bobPos.z = -(walkInput.y * travelLimit.z);
    }

    [Header("Bob Rotation")]
    public Vector3 multiplier = Vector3.one; // scale each rotational axis seperately
    private Vector3 bobEulerRot;
    private void BobRotation()
    {
        if (!bobRotationEnable) { bobEulerRot = Vector3.zero; return; }
        //pitch, half amplitude if idle
        bobEulerRot.x = walkInput != Vector2.zero ? multiplier.x * Mathf.Sin(2 * speedCurve) : multiplier.x * (Mathf.Sin(2 * speedCurve) / 2);
        // yaw, zero if idle
        bobEulerRot.y = walkInput != Vector2.zero ? multiplier.y * curveCos                  : 0;
        // roll, zero if idle
        bobEulerRot.z = walkInput != Vector2.zero ? multiplier.z * curveCos * walkInput.x    : 0;
    }

    float smooth = 10f;
    float smoothRot = 12f;
    private void CompositePositionRotation()
    {
        // get current position and desired position after sway
        Vector3 currentBasePosition = transform.localPosition;
        Vector3 targetPosition = originalPosition + swayPos + bobPos;
        // smoothly move
        transform.localPosition = Vector3.Lerp(currentBasePosition, targetPosition, Time.deltaTime * smooth);

        // get current rotation and desired rotation after sway
        Quaternion currentBaseRotation = transform.localRotation;
        Quaternion targetRotation = originalRotation * Quaternion.Euler(swayEulerRot) * Quaternion.Euler(bobEulerRot);
        // smoothly rotate
        transform.localRotation = Quaternion.Slerp(currentBaseRotation, targetRotation, Time.deltaTime * smoothRot);
    }
}
