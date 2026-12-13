using System.Collections;
using UnityEngine;

// Nest hanging above the arena. It falls when pulled and explodes when it hits the boss or the ground.
[RequireComponent(typeof(Rigidbody2D))]
public class WaspNest : StalkerHazard
{
    [Header("Nest Settings")]
    [SerializeField] private float fallGravityScale = 3.5f;
    [SerializeField] private float maxFallTime = 4f;

    private Rigidbody2D rb;
    private int groundLayerIndex;

    protected override void Awake()
    {
        base.Awake();

        groundLayerIndex = LayerMask.NameToLayer(Layers.GROUND);
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    protected override void OnTriggered()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = fallGravityScale;
        StartCoroutine(FallTimeoutRoutine());
    }

    private void OnTriggerEnter2D(Collider2D other) => HandleContact(other);

    private void OnTriggerStay2D(Collider2D other) => HandleContact(other);

    private void HandleContact(Collider2D other)
    {
        if (!IsTriggered || HasExploded || other.isTrigger) return;

        bool hitBoss = other.GetComponentInParent<BossBase>() != null;
        // Colliders with an effector are one-way platforms, the nest falls through them
        bool hitGround = other.gameObject.layer == groundLayerIndex && !other.usedByEffector;
        if (hitBoss || hitGround)
        {
            Burst();
        }
    }

    private void Burst()
    {
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        Explode();
    }

    // Safety limit for a nest that did not hit anything
    private IEnumerator FallTimeoutRoutine()
    {
        yield return new WaitForSeconds(maxFallTime);
        if (!HasExploded) Burst();
    }
}
