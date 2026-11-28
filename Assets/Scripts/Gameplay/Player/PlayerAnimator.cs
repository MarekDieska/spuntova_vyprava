using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Sprite wallSlideSprite;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private PlayerMovement playerMovement;
    private PlayerInput playerInput;
    private PlayerHealth playerHealth;
    private ConeLightAbility coneLight;
    private MovableLightAbility movableLight;
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int IsLightHash = Animator.StringToHash("IsLight");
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
        animator.SetTrigger("Death");
    }

    private void Update()
    {
        UpdateAnimationParameters();
    }

    private void LateUpdate()
    {
        if (wallSlideSprite != null && playerMovement.IsWallSliding)
        {
            spriteRenderer.sprite = wallSlideSprite;
            SetFacingDirection(-Mathf.Sign(playerMovement.MoveInput));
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

        animator.SetBool(IsMovingHash, isMoving);
        animator.SetBool(IsLightHash, isLightActive);
    }
    private void HandleVisualFlipping()
    {
        float facingInput = playerMovement.IsFrozen ? 0f : playerMovement.MoveInput;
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
