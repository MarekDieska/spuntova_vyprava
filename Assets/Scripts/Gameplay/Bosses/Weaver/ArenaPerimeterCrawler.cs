using UnityEngine;

// Moves the Weaver along the floor, walls and ceiling. The perimeter is a closed loop of waypoints and the body rotates to match the surface.
[RequireComponent(typeof(Rigidbody2D))]
public class ArenaPerimeterCrawler : MonoBehaviour
{
    public enum SurfaceType { Floor, LeftWall, RightWall, Ceiling }

    [Header("Perimeter Loop")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float rotationAlignSpeed = 16f;

    public SurfaceType CurrentSurface { get; private set; } = SurfaceType.Floor;
    public Vector2 SurfaceNormal { get; private set; } = Vector2.up;
    public Vector2 MoveDirection { get; private set; } = Vector2.right;
    public int LoopDirection { get; private set; } = 1;

    private Rigidbody2D rb;
    private Vector2[] loopPoints;
    private int currentSegmentStartIndex = 0;

    public bool HasValidLoop => loopPoints != null && loopPoints.Length >= 3;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.useFullKinematicContacts = true;

        loopPoints = BuildPerimeterPoints();
        if (HasValidLoop)
        {
            SnapToNearestSegment();
        }
    }

    public void MoveAlongPerimeter(float speed, float fixedDeltaTime)
    {
        if (!HasValidLoop || speed <= 0f) return;

        Vector2 currentPos = rb.position;
        float remainingStep = speed * fixedDeltaTime;
        int safetyGuard = 0;

        // One step can pass over several waypoints, so the rest of the distance continues on the next segment
        while (remainingStep > 0.0001f && safetyGuard < loopPoints.Length)
        {
            safetyGuard++;

            int nextIndex = GetNextIndex(currentSegmentStartIndex, LoopDirection);
            Vector2 startPos = loopPoints[currentSegmentStartIndex];
            Vector2 endPos = loopPoints[nextIndex];

            Vector2 toTarget = endPos - currentPos;
            float distanceToWaypoint = toTarget.magnitude;

            UpdateSurfaceFromSegment(startPos, endPos);

            if (distanceToWaypoint <= remainingStep)
            {
                currentPos = endPos;
                remainingStep -= distanceToWaypoint;
                currentSegmentStartIndex = nextIndex;
            }
            else
            {
                MoveDirection = toTarget / distanceToWaypoint;
                currentPos += MoveDirection * remainingStep;
                remainingStep = 0f;
            }
        }

        rb.MovePosition(currentPos);
        AlignRotation(fixedDeltaTime);
    }

    public void ReverseDirection()
    {
        if (!HasValidLoop) return;

        LoopDirection *= -1;
        // The end of the current segment becomes its start
        currentSegmentStartIndex = GetNextIndex(currentSegmentStartIndex, -LoopDirection);

        int nextIndex = GetNextIndex(currentSegmentStartIndex, LoopDirection);
        UpdateSurfaceFromSegment(loopPoints[currentSegmentStartIndex], loopPoints[nextIndex]);
    }

    public void ResetToStart()
    {
        if (!HasValidLoop) return;

        LoopDirection = 1;
        currentSegmentStartIndex = 0;
        Vector2 startPos = loopPoints[0];

        rb.position = startPos;
        transform.position = startPos;

        int nextIndex = GetNextIndex(0, 1);
        UpdateSurfaceFromSegment(startPos, loopPoints[nextIndex]);
        transform.rotation = GetTargetSurfaceRotation();
    }

    private Vector2[] BuildPerimeterPoints()
    {
        if (waypoints == null || waypoints.Length < 3)
        {
            Debug.LogWarning($"[ArenaPerimeterCrawler] {name} needs at least 3 waypoints assigned.", this);
            return null;
        }

        Vector2[] points = new Vector2[waypoints.Length];
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
            {
                Debug.LogWarning($"[ArenaPerimeterCrawler] Waypoint {i} on {name} is null.", this);
                return null;
            }
            points[i] = waypoints[i].position;
        }

        return points;
    }

    private void UpdateSurfaceFromSegment(Vector2 from, Vector2 to)
    {
        Vector2 tangent = (to - from).normalized;
        if (tangent.sqrMagnitude < 0.001f) return;

        MoveDirection = tangent;

        // The normal has to point into the arena, its side depends on the direction around the loop
        Vector2 rightHandNormal = new Vector2(tangent.y, -tangent.x);
        Vector2 leftHandNormal = new Vector2(-tangent.y, tangent.x);
        SurfaceNormal = LoopDirection == 1 ? rightHandNormal : leftHandNormal;

        if (Mathf.Abs(SurfaceNormal.y) >= Mathf.Abs(SurfaceNormal.x))
            CurrentSurface = SurfaceNormal.y >= 0f ? SurfaceType.Floor : SurfaceType.Ceiling;
        else
            CurrentSurface = SurfaceNormal.x >= 0f ? SurfaceType.LeftWall : SurfaceType.RightWall;
    }

    private void AlignRotation(float deltaTime)
    {
        transform.rotation = Quaternion.Slerp(transform.rotation, GetTargetSurfaceRotation(), rotationAlignSpeed * deltaTime);
    }

    private Quaternion GetTargetSurfaceRotation()
    {
        // The sprite points up by default, while angle 0 points to the right
        float angle = Mathf.Atan2(SurfaceNormal.y, SurfaceNormal.x) * Mathf.Rad2Deg - 90f;
        return Quaternion.Euler(0f, 0f, angle);
    }

    private void SnapToNearestSegment()
    {
        Vector2 pos = transform.position;
        float bestDistSq = float.MaxValue;
        int bestIndex = 0;

        for (int i = 0; i < loopPoints.Length; i++)
        {
            float distSq = (loopPoints[i] - pos).sqrMagnitude;
            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                bestIndex = i;
            }
        }

        currentSegmentStartIndex = bestIndex;
        int nextIndex = GetNextIndex(currentSegmentStartIndex, LoopDirection);
        UpdateSurfaceFromSegment(loopPoints[currentSegmentStartIndex], loopPoints[nextIndex]);
        transform.rotation = GetTargetSurfaceRotation();
    }

    private int GetNextIndex(int index, int step)
    {
        int count = loopPoints.Length;
        // Adding count keeps the index positive when going backwards
        return (index + step + count) % count;
    }

    private void OnDrawGizmosSelected()
    {
        Vector2[] preview = BuildPerimeterPoints();
        if (preview == null || preview.Length < 3) return;

        Gizmos.color = Color.magenta;
        for (int i = 0; i < preview.Length; i++)
        {
            Vector2 current = preview[i];
            Vector2 next = preview[(i + 1) % preview.Length];
            Gizmos.DrawLine(current, next);
            Gizmos.DrawSphere(current, 0.2f);
        }
    }
}