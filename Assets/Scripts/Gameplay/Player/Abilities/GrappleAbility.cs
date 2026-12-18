using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GrappleAbility : MonoBehaviour
{
    [Header("Targeting")]
    [SerializeField] LayerMask obstacleMask;
    [SerializeField] float regrabCooldown = 0.15f;

    [Header("Swinging")]
    [SerializeField] float swingForce = 25f;
    [SerializeField] float maxSwingSpeed = 12f;
    [SerializeField] float releaseBoost = 0.0f;
    [SerializeField] float swingDamping = 2f;
    float normalDamping;

    [Header("Pulling")]
    [SerializeField] float pullLineDuration = 0.15f;

    public bool IsGrappled {get; private set; }

    PlayerInput input;
    PlayerMovement movement;

    Rigidbody2D rb;
    DistanceJoint2D joint;
    LineRenderer line;

    GrapplePoint current;
    GrapplePoint target;
    float cooldownTimer;
    float horizontalInput;
    bool grapplePressed, jumpPressed;
    float pullLineTimer;
    Vector2 pullLineEnd;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        input = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
        joint = GetComponent<DistanceJoint2D>();
        line = GetComponent<LineRenderer>();

        normalDamping = rb.linearDamping;

        joint.enabled = false;
        joint.autoConfigureConnectedAnchor = false;
        joint.autoConfigureDistance = false;
        joint.maxDistanceOnly = true;
        joint.enableCollision = true;
        line.positionCount = 2;
        line.enabled = false;
    }

    private void Update()
    {
        horizontalInput = movement.MoveInput;
        grapplePressed |= input.GrapplePressedThisFrame;
        jumpPressed |= input.JumpPressedThisFrame;

        cooldownTimer -= Time.deltaTime;

        // The point we hang from can be destroyed or disabled while swinging
        if (IsGrappled && (current == null || !current.isActiveAndEnabled))
            Release();

        target = FindTarget();

        if (target != null) target.Renderer.color = Color.yellow;
        if (current != null) current.Renderer.color = Color.red;

        if (IsGrappled)
        {
            line.SetPosition(0, transform.position);
            line.SetPosition(1, current.Position);
        }
        else if (pullLineTimer > 0f)
        {
            pullLineTimer -= Time.deltaTime;
            line.SetPosition(0, transform.position);
            line.SetPosition(1, pullLineEnd);
            line.enabled = pullLineTimer > 0f;
        }
    }

    private void FixedUpdate()
    {
        if (grapplePressed && target != null && target.isActiveAndEnabled && cooldownTimer <= 0f)
        {
            if (target.Type == GrapplePoint.GrappleType.Pull)
                PullPoint(target);
            else
                Attach(target);
        }
        else if (jumpPressed && IsGrappled)
        {
            Release();
        }

        if (IsGrappled)
        {
            Swing();
        }

        grapplePressed = false;
        jumpPressed = false;
    }

    private GrapplePoint FindTarget()
    {
        GrapplePoint best = null;
        float bestDist = float.MaxValue;
        Vector2 pos = transform.position;

        foreach(var p in GrapplePoint.All)
        {
            if (p == current) continue;
            float d = Vector2.Distance(pos, p.Position);
            if (d > p.MaxRange || d >= bestDist) { p.Renderer.color = Color.cyan; continue; }
            RaycastHit2D hit = Physics2D.Linecast(pos, p.Position, obstacleMask);
            if (hit && !hit.collider.transform.IsChildOf(p.transform)) { p.Renderer.color = Color.cyan; continue; }

            best = p;
            bestDist = d;
        }
        return best;
    }

    private void PullPoint(GrapplePoint point)
    {
        cooldownTimer = regrabCooldown;

        // While swinging the line already shows the rope we hang from
        if (!IsGrappled)
        {
            pullLineEnd = point.Position;
            pullLineTimer = pullLineDuration;
            line.SetPosition(0, transform.position);
            line.SetPosition(1, pullLineEnd);
            line.enabled = true;
        }

        point.Pull(transform.position);
    }

    private void Attach(GrapplePoint point)
    {
        current = point;
        pullLineTimer = 0f;
        current.Renderer.color = Color.red;
        joint.connectedAnchor = point.Position;
        joint.distance = point.RopeLength;
        joint.enabled = true;

        IsGrappled = true;
        line.enabled = true;

        rb.linearDamping = swingDamping;

        movement.State = PlayerMovement.PlayerState.Grappled;
        movement.RefillDash();
    }

    private void Swing()
    {
        rb.linearDamping = movement.IsGrounded ? normalDamping : swingDamping;
        if (movement.IsGrounded) return;

        Vector2 toPlayer = rb.position - current.Position;
        Vector2 tangent = new Vector2(-toPlayer.y, toPlayer.x).normalized;

        if (Mathf.Abs(horizontalInput) > 0.01f)
        {
            float side = Mathf.Sign(Vector2.Dot(tangent, Vector2.right * horizontalInput));
            if (rb.linearVelocity.magnitude < maxSwingSpeed)
            {
                rb.AddForce(side * swingForce * tangent);
            }
        }
    }

    public void Detach()
    {
        if (!IsGrappled) return;

        Release();
        movement.GrappleJump = false;
    }

    private void Release()
    {
        joint.enabled = false;
        IsGrappled = false;
        line.enabled = false;
        cooldownTimer = regrabCooldown;

        rb.linearVelocity *= releaseBoost;
        current = null;

        rb.linearDamping = normalDamping;
        movement.State = PlayerMovement.PlayerState.Normal;
        movement.GrappleJump = true;
        movement.AirJumpsLeft = movement.GetMaxAirJumps;
    }
}