using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class MovingPlatform : MonoBehaviour
{
    private const float Skin = 0.05f;

    public float horizontalSpeed;
    public float horizontalDistance;
    public float verticalSpeed;
    public float verticalDistance;
    public LayerMask wallLayers = 1 << 0 | 1 << 3;

    public Vector2 Velocity { get; private set; }

    private readonly RaycastHit2D[] hits = new RaycastHit2D[8];
    private Rigidbody2D body;
    private BoxCollider2D col;
    private ContactFilter2D wallFilter;
    private Vector2 startPosition;
    private bool movingOutX = true;
    private bool movingOutY = true;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.freezeRotation = true;
        startPosition = body.position;
        wallFilter.SetLayerMask(wallLayers);
        wallFilter.useTriggers = false;
    }

    void FixedUpdate()
    {
        Vector2 position = body.position;
        position.x = MoveAxis(position.x, startPosition.x, horizontalDistance, horizontalSpeed, Vector2.right, ref movingOutX);
        position.y = MoveAxis(position.y, startPosition.y, verticalDistance, verticalSpeed, Vector2.up, ref movingOutY);
        Velocity = (position - body.position) / Time.fixedDeltaTime;
        body.MovePosition(position);
    }

    float MoveAxis(float current, float start, float distance, float speed, Vector2 axis, ref bool movingOut)
    {
        if (distance == 0f || speed <= 0f)
            return current;

        float target = movingOut ? start + distance : start;
        float next = Mathf.MoveTowards(current, target, speed * Time.fixedDeltaTime);
        float step = next - current;

        if (step != 0f && FreeDistance(axis * Mathf.Sign(step), Mathf.Abs(step), out float free))
        {
            movingOut = !movingOut;
            return current + Mathf.Sign(step) * free;
        }

        if (next == target)
            movingOut = !movingOut;
        return next;
    }

    bool FreeDistance(Vector2 direction, float distance, out float free)
    {
        free = distance;
        Vector2 size = col.bounds.size - Vector3.one * (Skin * 2f);
        int count = Physics2D.BoxCast(col.bounds.center, size, 0f, direction, wallFilter, hits, distance + Skin);
        bool blocked = false;

        for (int i = 0; i < count; i++)
        {
            if (hits[i].collider.attachedRigidbody == body || hits[i].distance <= 0f)
                continue;

            free = Mathf.Min(free, Mathf.Max(0f, hits[i].distance - Skin));
            blocked = true;
        }
        return blocked;
    }

    void OnDisable()
    {
        Velocity = Vector2.zero;
        if (body != null)
            body.linearVelocity = Vector2.zero;
    }
}
