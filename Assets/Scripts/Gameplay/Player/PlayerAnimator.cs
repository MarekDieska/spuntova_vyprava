using UnityEngine;

// Sets the player's animations and turns the sprite in the direction of movement or light.
[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] Sprite wallSlideSprite;
    //[SerializeField] Sprite jumpSprite;
    [SerializeField] Sprite gliderSprite;
    [SerializeField] float minLandingSpeed = 4f;
    SpriteRenderer spriteRenderer;
    private Animator animator;
    private PlayerMovement playerMovement;
    private PlayerInput playerInput;
    private PlayerHealth playerHealth;
    ConeLightAbility coneLight;
    MovableLightAbility movableLight;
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
        playerMovement.Landed += HandleLanded;
    }
    private void OnDisable()
    {
        playerHealth.OnDeathAction -= TriggerDeath;
        playerMovement.Landed -= HandleLanded;
    }
    private void TriggerDeath()
    {
        animator.SetTrigger(Anims.DEATH);
    }

    private void HandleLanded(float fallSpeed)
    {
        if (fallSpeed < minLandingSpeed) return;
        animator.SetTrigger(Anims.LAND);
    }

    private void Update()
    {
        UpdateAnimationParameters();
    }

    // Apply pose overrides after the Animator has set its sprite.
    void LateUpdate()
    {
        if (glider != null && glider.IsGliding)
        {
            if (gliderSprite != null)
            {
                spriteRenderer.sprite = gliderSprite;
            }
            SetFacingDirection(glider.AimDirection.x < 0f ? -1f : 1f);
            return;
        }

        if (wallSlideSprite != null && playerMovement.IsWallSliding)
        {
            spriteRenderer.sprite = wallSlideSprite;
            SetFacingDirection(-playerMovement.SlideWall);
            return;
        }

        // Old code using an AI generated sprite
        // if (jumpSprite != null && playerMovement.isActiveAndEnabled &&
        //     !playerMovement.IsGrounded && playerMovement.State == PlayerMovement.PlayerState.Normal)
        // {
        //     spriteRenderer.sprite = jumpSprite;
        // }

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
        animator.SetBool(Anims.IS_GROUNDED, playerMovement.IsGrounded);
        animator.SetFloat(Anims.VELOCITY_Y, playerMovement.Velocity.y);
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
    private void SetFacingDirection(float direction)
    {
        currentFacingDirection = direction;

        Vector3 localScale = transform.localScale;
        localScale.x = Mathf.Abs(localScale.x) * direction;
        transform.localScale = localScale;
    }
}
