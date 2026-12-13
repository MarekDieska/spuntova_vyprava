using System.Collections.Generic;
using UnityEngine;

// Second boss. Crawls around the arena, leaves sticky webs and shoots at the player. Holds the settings and states of the Weaver.
[RequireComponent(typeof(ArenaPerimeterCrawler))]
public class WeaverBoss : BossBase
{
    [Header("Camera")]
    [SerializeField] private float bossCameraSize = 6.5f;
    [Header("Movement")]
    [SerializeField] private float baseCrawlSpeed = 5.5f;
    [SerializeField] private float agitatedSpeedMultiplier = 1.55f;
    [Tooltip("Min and max seconds between decisions whether to turn around.")]
    [SerializeField] private Vector2 crawlSegmentDurationRange = new Vector2(2.5f, 4.5f);
    [Range(0f, 1f)]
    [SerializeField] private float directionFlipChance = 0.4f;
    [SerializeField] private Vector2 attackIntervalRange = new Vector2(2.0f, 3.5f);

    [Header("Swipe Attack")]
    [SerializeField] private float swipeTriggerRange = 4.2f;
    [SerializeField] private float swipeChargeTime = 0.3f;
    [SerializeField] private float timeBetweenSwipes = 0.15f;
    [SerializeField] private float swipeLungeSpeed = 7.5f;
    [SerializeField] private int swipeCount = 3;
    [SerializeField] private float swipeCooldown = 1.2f;
    [SerializeField] private GameObject swipeHitbox;
    [SerializeField] private Transform swipePivot;

    [Header("Passive Web Drops")]
    [SerializeField] private StickyWeb stickyWebPrefab;
    [SerializeField] private Vector2 webDropIntervalRange = new Vector2(2.0f, 3.8f);
    [Tooltip("Minimum distance between two webs.")]
    [SerializeField] private float minWebSpacing = 1.8f;
    [SerializeField] private int maxActiveWebs = 8;

    [Header("Web Volley Attack")]
    [SerializeField] private WebProjectile webProjectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float webVolleyTelegraphTime = 0.35f;
    [SerializeField] private int webShotsPerVolley = 3;
    [SerializeField] private float webFanAngle = 32f;

    [Header("Crystal Barrage Attack")]
    [SerializeField] private CrystalShardProjectile crystalProjectilePrefab;
    [SerializeField] private float crystalTelegraphTime = 0.4f;
    [SerializeField] private int crystalShardCount = 3;
    [SerializeField] private float crystalFanAngle = 28f;

    public ArenaPerimeterCrawler Crawler { get; private set; }
    public WeaverCrawlState CrawlState { get; private set; }
    public WeaverSwipeState SwipeState { get; private set; }
    public WeaverWebVolleyState WebVolleyState { get; private set; }
    public WeaverCrystalBarrageState CrystalBarrageState { get; private set; }

    public float SpeedMultiplier => IsAgitated ? agitatedSpeedMultiplier : 1f;
    public float CrawlSpeed => baseCrawlSpeed * SpeedMultiplier;
    public Vector2 CrawlSegmentDurationRange => crawlSegmentDurationRange / SpeedMultiplier;
    public float DirectionFlipChance => directionFlipChance;
    public Vector2 AttackIntervalRange => attackIntervalRange / SpeedMultiplier;
    public Vector2 WebDropIntervalRange => webDropIntervalRange / SpeedMultiplier;

    public float SwipeTriggerRange => swipeTriggerRange;
    public float SwipeChargeTime => swipeChargeTime / SpeedMultiplier;
    public float TimeBetweenSwipes => timeBetweenSwipes / SpeedMultiplier;
    public float SwipeLungeSpeed => swipeLungeSpeed * SpeedMultiplier;
    public int SwipeCount => swipeCount;
    public GameObject SwipeHitbox => swipeHitbox;
    public bool CanSwipe => Time.time >= nextAllowedSwipeTime;
    // Hides the base property, because the last stage of the fight keeps the Weaver agitated without light
    public new bool IsAgitated => isPermanentlyAgitated || base.IsAgitated;

    public int ActiveWebCount
    {
        get
        {
            CleanupDestroyedWebs();
            return spawnedWebs.Count;
        }
    }

    public WebProjectile WebProjectilePrefab => webProjectilePrefab;
    public Transform FirePoint => firePoint != null ? firePoint : transform;
    public float WebVolleyTelegraphTime => webVolleyTelegraphTime / SpeedMultiplier;
    public int WebShotsPerVolley => IsAgitated ? webShotsPerVolley + 1 : webShotsPerVolley;
    public float WebFanAngle => webFanAngle;

    public CrystalShardProjectile CrystalProjectilePrefab => crystalProjectilePrefab;
    public float CrystalTelegraphTime => crystalTelegraphTime / SpeedMultiplier;
    public int CrystalShardCount => IsAgitated ? crystalShardCount + 2 : crystalShardCount;
    public float CrystalFanAngle => crystalFanAngle;

    private readonly List<StickyWeb> spawnedWebs = new List<StickyWeb>();
    private SpriteRenderer spriteRenderer;
    private float nextAllowedSwipeTime;
    private CameraController2D cameraController;
    private bool isBossZoomActive;
    private bool isPermanentlyAgitated;

    protected override void Awake()
    {
        base.Awake();

        Crawler = GetComponent<ArenaPerimeterCrawler>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // Unlike the Mantis, crystals can hurt the Weaver at any time
        SetVulnerable(true);

        CrawlState = new WeaverCrawlState(this, StateMachine);
        DormantState = new BossDormantState(this, StateMachine, CrawlState);
        HitState = new BossHitState(this, StateMachine, CrawlState, hitStunDuration);
        SwipeState = new WeaverSwipeState(this, StateMachine);
        WebVolleyState = new WeaverWebVolleyState(this, StateMachine);
        CrystalBarrageState = new WeaverCrystalBarrageState(this, StateMachine);

        if (swipeHitbox != null)
            swipeHitbox.SetActive(false);
    }

    protected override void Start()
    {
        cameraController = Camera.main.GetComponent<CameraController2D>();
        base.Start();
        SetPrototypeColor(new Color(0.35f, 0.15f, 0.55f));
        StateMachine.Initialize(DormantState);
    }

    protected override void UpdateAgitationState(bool agitated)
    {
        base.UpdateAgitationState(agitated || isPermanentlyAgitated);
        if (!IsDead && StateMachine.CurrentState != DormantState)
        {
            RestoreDefaultColor();
        }
    }
    public void SetPermanentAgitation(bool permanent)
    {
        isPermanentlyAgitated = permanent;
        UpdateAgitationState(IsAgitated);
    }

    public void StartSwipeCooldown()
    {
        nextAllowedSwipeTime = Time.time + (swipeCooldown / SpeedMultiplier);
    }

    public void AlignFacingToDirection(Vector2 worldDirection)
    {
        if (worldDirection.sqrMagnitude < 0.001f) return;

        // The Weaver can be on a wall or ceiling, so left and right are relative to its rotation
        float dot = Vector2.Dot(transform.right, worldDirection.normalized);
        if (dot > 0.05f && !IsFacingRight) Flip();
        else if (dot < -0.05f && IsFacingRight) Flip();
    }

    public void FaceTargetOnSurface()
    {
        if (Target == null) return;
        Vector2 toTarget = (Vector2)Target.position - (Vector2)transform.position;
        AlignFacingToDirection(toTarget);
    }

    public bool TrySpawnWebAtCurrentPosition()
    {
        return TrySpawnWeb(transform.position, transform.rotation);
    }

    public bool TrySpawnWeb(Vector2 position, Quaternion rotation)
    {
        if (stickyWebPrefab == null) return false;

        CleanupDestroyedWebs();
        if (spawnedWebs.Count >= maxActiveWebs) return false;

        float minSpacingSq = minWebSpacing * minWebSpacing;
        for (int i = 0; i < spawnedWebs.Count; i++)
        {
            if (((Vector2)spawnedWebs[i].transform.position - position).sqrMagnitude < minSpacingSq)
                return false;
        }

        StickyWeb web = Instantiate(stickyWebPrefab, position, rotation);
        spawnedWebs.Add(web);
        return true;
    }

    public void ClearAllSpawnedWebs()
    {
        for (int i = spawnedWebs.Count - 1; i >= 0; i--)
        {
            if (spawnedWebs[i] != null)
                Destroy(spawnedWebs[i].gameObject);
        }
        spawnedWebs.Clear();
    }

    private void CleanupDestroyedWebs()
    {
        for (int i = spawnedWebs.Count - 1; i >= 0; i--)
        {
            if (spawnedWebs[i] == null)
                spawnedWebs.RemoveAt(i);
        }
    }
    public void AimSwipeAtTarget()
    {
        Transform pivot = swipePivot != null ? swipePivot : (swipeHitbox != null ? swipeHitbox.transform : null);
        if (pivot == null) return;

        Vector2 aimDir = Target != null
            ? (Vector2)Target.position - (Vector2)pivot.position
            : (Vector2)(transform.right * (IsFacingRight ? 1f : -1f));

        if (aimDir.sqrMagnitude < 0.0001f) return;

        float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        // The boss is flipped by a negative scale, which also mirrors the pivot
        if (pivot.lossyScale.x < 0f)
        {
            angle += 180f;
        }

        pivot.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void SetPrototypeColor(Color color)
    {
        if (spriteRenderer != null)
            spriteRenderer.color = color;
    }

    public void RestoreDefaultColor()
    {
        SetPrototypeColor(IsAgitated ? new Color(1f, 0.25f, 0.35f) : new Color(0.55f, 0.2f, 0.85f));
    }

    public override void OnHitStateEnter()
    {
        if (swipeHitbox != null) swipeHitbox.SetActive(false);
        SetPrototypeColor(Color.black);
    }

    public override void OnHitStateExit()
    {
        RestoreDefaultColor();
    }

    public void EnableBossCameraZoom()
    {
        if (isBossZoomActive) return;
        isBossZoomActive = true;

        if (cameraController != null)
            cameraController.SetBaseSize(bossCameraSize);
    }

    public void DisableBossCameraZoom()
    {
        if (!isBossZoomActive) return;
        isBossZoomActive = false;

        if (cameraController != null)
            cameraController.ResetBaseSize();
    }

    public override void ResetBoss()
    {
        isPermanentlyAgitated = false;
        base.ResetBoss();
        DisableBossCameraZoom();
        // The base reset turns the vulnerability off
        SetVulnerable(true);
        nextAllowedSwipeTime = 0f;

        if (swipeHitbox != null)
            swipeHitbox.SetActive(false);

        ClearAllSpawnedWebs();
        Crawler.ResetToStart();
        SetPrototypeColor(new Color(0.35f, 0.15f, 0.55f));
    }

    protected override void Die()
    {
        base.Die();
        DisableBossCameraZoom();
        if (swipeHitbox != null) swipeHitbox.SetActive(false);
        ClearAllSpawnedWebs();
        SetPrototypeColor(Color.gray);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, swipeTriggerRange);
    }
}