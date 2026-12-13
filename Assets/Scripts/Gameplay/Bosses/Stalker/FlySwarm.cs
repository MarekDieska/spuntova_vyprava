using UnityEngine;

// Flies released from a destroyed nest or pod. They chase the player until the light drives them away.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class FlySwarm : MonoBehaviour, ILightReactable
{
    [Header("Chase")]
    [SerializeField] private float chaseSpeed = 4.5f;
    [SerializeField] private float litSpeedMultiplier = 0.3f;
    [SerializeField] private float wobbleAmplitude = 1.2f;
    [SerializeField] private float wobbleFrequency = 3f;

    [Header("Attack")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float spawnGraceTime = 0.6f;
    [SerializeField] private float retreatTime = 1.2f;

    [Header("Light")]
    [SerializeField] private float lightTimeToDisperse = 1.6f;
    [SerializeField] private float recoveryRate = 0.5f;

    private Rigidbody2D rb;
    private SpriteRenderer[] renderers;
    private StalkerBoss stalker;
    private float lightExposure;
    private float graceTimer;
    private float retreatTimer;
    private float wobbleOffset;
    private bool isLit;
    private bool isDispersed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<Collider2D>().isTrigger = true;

        renderers = GetComponentsInChildren<SpriteRenderer>();
        // Random offset, so several swarms do not move in sync
        wobbleOffset = Random.Range(0f, 10f);
        graceTimer = spawnGraceTime;
    }

    public void Initialize(StalkerBoss boss)
    {
        stalker = boss;
    }

    private void Update()
    {
        graceTimer -= Time.deltaTime;
        retreatTimer -= Time.deltaTime;

        if (!isLit && lightExposure > 0f)
        {
            lightExposure = Mathf.Max(0f, lightExposure - recoveryRate * Time.deltaTime);
            UpdateAlpha();
        }
    }

    private void FixedUpdate()
    {
        if (stalker == null || stalker.Target == null || graceTimer > 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = ((Vector2)stalker.Target.position - rb.position).normalized;
        // After a bite the swarm backs off for a moment, so it cannot hurt the player continuously
        if (retreatTimer > 0f) direction = -direction;

        float speed = chaseSpeed * (isLit ? litSpeedMultiplier : 1f);
        // Movement to the sides makes the flight look less straight
        Vector2 sideways = new Vector2(-direction.y, direction.x);
        float wobble = Mathf.Sin((Time.time + wobbleOffset) * wobbleFrequency) * wobbleAmplitude;
        rb.linearVelocity = direction * speed + sideways * wobble;
    }

    private void OnTriggerEnter2D(Collider2D other) => TryBite(other);

    private void OnTriggerStay2D(Collider2D other) => TryBite(other);

    private void TryBite(Collider2D other)
    {
        if (isDispersed || graceTimer > 0f || retreatTimer > 0f) return;

        if (other.CompareTag(Tags.PLAYER) && other.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(damage);
            retreatTimer = retreatTime;
        }
    }

    public void OnLightEnter() => isLit = true;

    public void OnLightExit() => isLit = false;

    public void OnLightStay(float deltaTime)
    {
        if (isDispersed) return;

        lightExposure += deltaTime;
        UpdateAlpha();

        if (lightExposure >= lightTimeToDisperse)
        {
            isDispersed = true;
            Destroy(gameObject);
        }
    }

    private void UpdateAlpha()
    {
        float alpha = Mathf.Lerp(1f, 0.2f, lightExposure / lightTimeToDisperse);
        for (int i = 0; i < renderers.Length; i++)
        {
            Color color = renderers[i].color;
            color.a = alpha;
            renderers[i].color = color;
        }
    }
}
