using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    public float horizontalSpeed;
    public float horizontalDistance;
    public float verticalSpeed;
    public float verticalDistance;
    public Vector2 Velocity;

    Rigidbody2D body;
    Vector2 startPosition;
    bool movingOutX = true;
    bool movingOutY = true;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        startPosition = body.position;
    }

    void FixedUpdate()
    {
        Vector2 position = body.position;

        position.x = MoveAxis(position.x, startPosition.x, horizontalDistance, horizontalSpeed, ref movingOutX);
        position.y = MoveAxis(position.y, startPosition.y, verticalDistance, verticalSpeed, ref movingOutY);

        Velocity = (position - body.position) / Time.fixedDeltaTime;
        body.MovePosition(position);
    }

    float MoveAxis(float current, float start, float distance, float speed, ref bool movingOut)
    {
        float target = start;

        if (movingOut == true)
        {
            target = start + distance;
        }

        float next = Mathf.MoveTowards(current, target, speed * Time.fixedDeltaTime);

        if (next == target)
        {
            movingOut = !movingOut;
        }

        return next;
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
