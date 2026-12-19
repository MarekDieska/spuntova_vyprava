using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    const float Skin = 0.05f;

    public float horizontalSpeed;
    public float horizontalDistance;
    public float verticalSpeed;
    public float verticalDistance;
    public Vector2 Velocity;

    Rigidbody2D body;
    BoxCollider2D boxCollider;
    Vector2 startPosition;
    int wallMask;
    bool movingOutX = true;
    bool movingOutY = true;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();

        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.freezeRotation = true;

        startPosition = body.position;
        wallMask = LayerMask.GetMask("Default", "Ground");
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
        {
            return current;
        }

        float target = start;

        if (movingOut == true)
        {
            target = start + distance;
        }

        float maxStep = speed * Time.fixedDeltaTime;
        float next = current;

        if (target > current)
        {
            next = current + maxStep;

            if (next > target)
            {
                next = target;
            }
        }
        else
        {
            next = current - maxStep;

            if (next < target)
            {
                next = target;
            }
        }

        float step = next - current;
        float direction = 1f;

        if (step < 0f)
        {
            direction = -1f;
            step = -step;
        }

        if (step != 0f)
        {
            float free = GetFreeDistance(axis * direction, step);

            if (free < step)
            {
                movingOut = !movingOut;
                return current + direction * free;
            }
        }

        if (next == target)
        {
            movingOut = !movingOut;
        }

        return next;
    }

    float GetFreeDistance(Vector2 direction, float distance)
    {
        float free = distance;

        Vector2 size = boxCollider.bounds.size;
        size.x = size.x - Skin * 2f;
        size.y = size.y - Skin * 2f;

        RaycastHit2D[] hits = Physics2D.BoxCastAll(boxCollider.bounds.center, size, 0f, direction, distance + Skin, wallMask);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].collider.isTrigger == false && hits[i].collider.attachedRigidbody != body && hits[i].distance > 0f)
            {
                float room = hits[i].distance - Skin;

                if (room < 0f)
                {
                    room = 0f;
                }

                if (room < free)
                {
                    free = room;
                }
            }
        }

        return free;
    }

    void OnDisable()
    {
        Velocity = Vector2.zero;

        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
        }
    }
}
