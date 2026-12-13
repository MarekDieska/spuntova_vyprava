using System.Collections;
using UnityEngine;

// Shadow copy of the Stalker that shows its lane and then dashes across the arena.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ShadowEcho : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [Range(0f, 1f)]
    [SerializeField] private float warningAlpha = 0.3f;
    [SerializeField] private LineRenderer laneWarning;

    private Rigidbody2D rb;
    private Collider2D echoCollider;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        echoCollider = GetComponent<Collider2D>();
        echoCollider.isTrigger = true;
        echoCollider.enabled = false;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Initialize(Vector2 direction, float distance, float speed, float warningTime)
    {
        if (direction.x < 0f)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1f;
            transform.localScale = scale;
        }
        StartCoroutine(DashRoutine(direction, distance, speed, warningTime));
    }

    private IEnumerator DashRoutine(Vector2 direction, float distance, float speed, float warningTime)
    {
        SetAlpha(warningAlpha);
        if (laneWarning != null)
        {
            Vector3 start = transform.position;
            laneWarning.useWorldSpace = true;
            laneWarning.positionCount = 2;
            laneWarning.SetPosition(0, start);
            laneWarning.SetPosition(1, start + (Vector3)(direction * distance));
            laneWarning.enabled = true;
        }

        yield return new WaitForSeconds(warningTime);

        SetAlpha(1f);
        if (laneWarning != null) laneWarning.enabled = false;
        echoCollider.enabled = true;
        rb.linearVelocity = direction * speed;

        yield return new WaitForSeconds(distance / Mathf.Max(0.1f, speed));
        Destroy(gameObject);
    }

    private void SetAlpha(float alpha)
    {
        if (spriteRenderer == null) return;
        Color color = spriteRenderer.color;
        color.a = alpha;
        spriteRenderer.color = color;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(Tags.PLAYER) && other.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(damage);
        }
    }
}
