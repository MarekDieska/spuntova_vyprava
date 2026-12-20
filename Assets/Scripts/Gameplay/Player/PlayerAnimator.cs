using UnityEngine;

// Sets the player's animations and turns the sprite in the direction of movement or light.
[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    private const float GlideLyingAngle = -90f;

    [SerializeField] private Sprite wallSlideSprite;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private PlayerMovement playerMovement;
    private PlayerInput playerInput;
    private PlayerHealth playerHealth;
    private ConeLightAbility coneLight;
    private MovableLightAbility movableLight;
    private GliderAbility glider;
    private float currentFacingDirection = 1f;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerMovement = GetComponentInParent<PlayerMovement>();
        playerInput = GetComponentInParent<PlayerInput>();
        coneLight = GetComponentInParent<ConeLightAbility>();
        movableLight = GetComponentInParent<MovableLightAbility>();
        playerHealth = GetComponentInParent<PlayerHealth>();
        glider = GetComponentInParent<GliderAbility>();
    }
    private void OnEnable()
    {
        playerHealth.OnDeathAction += TriggerDeath;
    }
    private void OnDisable()
    {
        playerHealth.OnDeathAction -= TriggerDeath;
    }
    private void TriggerDeath()
    {
        animator.SetTrigger(Anims.DEATH);
    }

    private void Update()
    {
        UpdateAnimationParameters();
    }

    // Runs after the Animator, otherwise it would overwrite the wall slide sprite
    private void LateUpdate()
    {
        if (glider != null && glider.IsGliding)
        {
            FaceGlideAim();
            return;
        }

        transform.localRotation = Quaternion.identity;

        if (wallSlideSprite != null && playerMovement.IsWallSliding)
        {
            spriteRenderer.sprite = wallSlideSprite;
            SetFacingDirection(-playerMovement.SlideWall);
            return;
        }

        HandleVisualFlipping();
    }

    private void UpdateAnimationParameters()
    {
        if (animator == null) return;

        bool isMoving = false;
        if (playerMovement != null)
        {
            isMoving = Mathf.Abs(playerMovement.MoveInput) > 0.01f && playerMovement.IsGrounded && !playerMovement.IsFrozen;
        }

        bool isLightActive = false;
        if (playerInput != null)
        {
            isLightActive = playerInput.LightHeld;

        }

        animator.SetBool(Anims.IS_MOVING, isMoving);
        animator.SetBool(Anims.IS_LIGHT, isLightActive);
    }
    private void HandleVisualFlipping()
    {
        float facingInput = playerMovement.IsFrozen ? 0f : playerMovement.MoveInput;
        // When the light is on, the player faces the direction of the light
        if (coneLight != null && coneLight.IsShining)
        {
            facingInput = coneLight.AimDirection.normalized.x;
        }
        else if (movableLight != null && movableLight.IsShining)
        {
            facingInput = movableLight.AimDirection.normalized.x;
        }

        if (facingInput > 0.01f && currentFacingDirection != 1f)
        {
            SetFacingDirection(1f);
        }
        else if (facingInput < -0.01f && currentFacingDirection != -1f)
        {
            SetFacingDirection(-1f);
        }
    }
    private void FaceGlideAim()
    {
        Vector2 aim = glider.AimDirection;
        SetFacingDirection(aim.x < 0f ? -1f : 1f);
        transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg + GlideLyingAngle);
    }

    private void SetFacingDirection(float direction)
    {
        currentFacingDirection = direction;

        Vector3 localScale = transform.localScale;
        localScale.x = Mathf.Abs(localScale.x) * direction;
        transform.localScale = localScale;
    }
}
