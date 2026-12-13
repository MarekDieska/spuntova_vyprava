using System.Collections;
using UnityEngine;

// Ceiling crystal that falls after it is charged by light and can hit the Weaver under it. It returns to the ceiling when the hazard reforms.
[RequireComponent(typeof(Rigidbody2D), typeof(BossHazard), typeof(TemporalLightCharger))]
public class FallingCrystalHazard : MonoBehaviour
{
    [Header("Crystal Settings")]
    [SerializeField] private float fallGravityScale = 3.5f;
    [SerializeField] private float groundLingerDuration = 2f;

    private Rigidbody2D rb;
    private BossHazard hazard;
    private TemporalLightCharger lightCharger;

    private Vector3 originPosition;
    private Quaternion originRotation;
    private bool hasDropped = false;
    private int groundLayerIndex;
    private Coroutine groundLingerRoutine;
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
        // The light charge can run out during the fall, but a falling crystal has to stay dangerous
        if (hasDropped && !hazard.IsSpent && !hazard.IsActive)
        {
            hazard.SetActive(true);
        }
    }

    private void HandleChargeStateChanged(bool isCharged)
    {
        if (!isCharged || hasDropped || hazard.IsSpent) return;

        hasDropped = true;
        hazard.SetActive(true);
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
            groundLingerRoutine = StartCoroutine(GroundLingerRoutine());
        }
    }

    private IEnumerator GroundLingerRoutine()
    {
        yield return new WaitForSeconds(groundLingerDuration);
        groundLingerRoutine = null;

        if (!hazard.IsSpent)
        {
            hazard.SpendWithoutHit();
        }
    }
    private void HandleHazardExpended()
    {
        StopLingerRoutine();
        StopFallingMotion();
    }

    private void HandleHazardReformed()
    {
        StopLingerRoutine();
        hasDropped = false;
        transform.SetPositionAndRotation(originPosition, originRotation);
        FreezeAtCeiling();
    }
    private void StopLingerRoutine()
    {
        if (groundLingerRoutine != null)
        {
            StopCoroutine(groundLingerRoutine);
            groundLingerRoutine = null;
        }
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