using UnityEngine;

[DefaultExecutionOrder(100)]
public class GliderAbility : MonoBehaviour
{
    const float DownInputThreshold = 0.5f;
    const float LyingAngle = -90f;

    [SerializeField] float turnSpeed = 180f;
    [SerializeField] float glideSpeed = 10f;

    public bool IsGliding { get; private set; }
    public Vector2 AimDirection { get; private set; } = Vector2.right;

    PlayerInput input;
    PlayerMovement movement;
    Rigidbody2D rb;
    Camera mainCamera;
    float angle;

    private void Awake()
    {
        input = GetComponent<PlayerInput>();
        movement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        Vector2 toMouse = mainCamera.ScreenToWorldPoint(input.MouseScreenPosition) - transform.position;
        if (toMouse.sqrMagnitude > 0.01f)
            AimDirection = toMouse.normalized;

        bool stopPressed = input.GlidePressedThisFrame || input.JumpPressedThisFrame || input.VerticalInput < -DownInputThreshold;
        if (IsGliding && stopPressed)
        {
            StopGlide();
        }
        else if (input.GlidePressedThisFrame && CanGlide())
        {
            angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            IsGliding = true;
        }
    }

    private void FixedUpdate()
    {
        if (IsGliding && !CanGlide())
            StopGlide();
        if (!IsGliding)
            return;

        float targetAngle = Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg;
        angle = Mathf.MoveTowardsAngle(angle, targetAngle, turnSpeed * Time.fixedDeltaTime);
        rb.linearVelocity = Quaternion.Euler(0f, 0f, angle) * Vector2.right * glideSpeed;
        rb.rotation = targetAngle + LyingAngle;
    }

    private void StopGlide()
    {
        IsGliding = false;
        rb.rotation = 0f;
    }

    private bool CanGlide()
    {
        return PlayerAbilityManager.Instance != null
            && PlayerAbilityManager.Instance.IsUnlocked(AbilityType.Glide)
            && movement.enabled
            && movement.State == PlayerMovement.PlayerState.Normal
            && !movement.IsGrounded
            && !movement.IsWallSliding
            && !movement.IsDashing;
    }
}
