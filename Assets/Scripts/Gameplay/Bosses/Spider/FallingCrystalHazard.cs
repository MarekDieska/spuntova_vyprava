using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BossHazard), typeof(TemporalLightCharger))]
public class FallingCrystalHazard : MonoBehaviour
{
    [Header("Fall Settings")]
    [SerializeField] private float fallGravityScale = 3.5f;

    private Rigidbody2D rb;
    private BossHazard hazard;
    private TemporalLightCharger lightCharger;

    private Vector3 originPosition;
    private Quaternion originRotation;
    private bool hasDropped = false;
    private int groundLayerIndex;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hazard = GetComponent<BossHazard>();
        lightCharger = GetComponent<TemporalLightCharger>();

        groundLayerIndex = LayerMask.NameToLayer(Layers.GROUND);

        originPosition = transform.position;
        originRotation = transform.rotation;

        FreezeAtCeiling();
    }

    private void OnEnable()
    {
        lightCharger.OnChargeStateChangedAction += HandleChargeStateChanged;
        hazard.OnHazardExpended += HandleHazardExpended;
        hazard.OnHazardReformed += HandleHazardReformed;
    }

    private void OnDisable()
    {
        lightCharger.OnChargeStateChangedAction -= HandleChargeStateChanged;
        hazard.OnHazardExpended -= HandleHazardExpended;
        hazard.OnHazardReformed -= HandleHazardReformed;
    }

    private void FixedUpdate()
    {
        if (hasDropped && !hazard.IsSpent && !hazard.IsActive)
        {
            hazard.SetActive(true);
        }
    }

    private void HandleChargeStateChanged(bool isCharged)
    {
        if (!isCharged || hasDropped || hazard.IsSpent) return;

        hasDropped = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = fallGravityScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasDropped || hazard.IsSpent || other.isTrigger) return;

        // If it hits the cave floor/ground before hitting the boss, shatter and start auto-reform
        if (other.gameObject.layer == groundLayerIndex)
        {
            StopFallingMotion();
            hazard.SpendWithoutHit();
        }
    }

    private void HandleHazardExpended()
    {
        StopFallingMotion();
    }

    private void HandleHazardReformed()
    {
        hasDropped = false;
        transform.SetPositionAndRotation(originPosition, originRotation);
        FreezeAtCeiling();
    }

    private void FreezeAtCeiling()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void StopFallingMotion()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }
}