using UnityEngine;

// Web shot of the Weaver. Damages the player or leaves a sticky web where it hits the ground.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class WebProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 11f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifetime = 5f;

    private GameObject owner;
    private WeaverBoss weaverOwner;
    private int groundLayerIndex;
    private bool hasImpacted = false;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    public void Initialize(Vector2 direction, GameObject ownerObject, WeaverBoss bossOwner)
    {
        owner = ownerObject;
        weaverOwner = bossOwner;
        groundLayerIndex = LayerMask.NameToLayer(Layers.GROUND);

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = direction.normalized * speed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasImpacted || other.gameObject == owner || other.isTrigger) return;

        if (other.gameObject.CompareTag(Tags.PLAYER) && other.TryGetComponent(out IDamageable damageable))
        {
            hasImpacted = true;
            damageable.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Colliders with an effector are one-way platforms, the web flies through them
        if (other.gameObject.layer == groundLayerIndex && !other.usedByEffector)
        {
            hasImpacted = true;
            Vector2 hitPoint = other.ClosestPoint(transform.position);

            if (weaverOwner != null)
            {
                weaverOwner.TrySpawnWeb(hitPoint, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}