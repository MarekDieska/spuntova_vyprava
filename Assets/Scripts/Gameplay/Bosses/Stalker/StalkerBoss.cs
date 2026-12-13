using System.Collections.Generic;
using UnityEngine;

// Third boss. Holds the settings and states of the Stalker and spawns everything used in the fight.
public class StalkerBoss : BossBase
{
    [Header("Arena")]
    [SerializeField] private BoxCollider2D arenaBounds;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float bossCameraSize = 8f;

    [Header("Prowl State")]
    [SerializeField] private float prowlSpeed = 5f;
    [SerializeField] private float agitatedSpeedMultiplier = 1.4f;
    [SerializeField] private Vector2 attackIntervalRange = new Vector2(1.2f, 2.2f);
    [Range(0f, 1f)]
    [SerializeField] private float dashAttackChance = 0.55f;
    [Tooltip("After this many attacks the Stalker has to summon roots.")]
    [SerializeField] private int maxAttacksBetweenRoots = 2;

    [Header("Shadow Dash")]
    [SerializeField] private float dashTelegraphTime = 0.55f;
    [Tooltip("Seconds before the dash when the Stalker stops aiming, gives the player time to dodge.")]
    [SerializeField] private float dashAimLockTime = 0.25f;
    [SerializeField] private float dashSpeed = 22f;
    [Tooltip("How far behind the player the dash ends.")]
    [SerializeField] private float dashOvershoot = 4f;
    [SerializeField] private float timeBetweenDashes = 0.3f;
    [SerializeField] private int dashCount = 1;
    [SerializeField] private int agitatedDashCount = 3;

    [Header("Antler Sweep")]
    [SerializeField] private GameObject sweepHitbox;
    [SerializeField] private Transform sweepPivot;
    [SerializeField] private float sweepTriggerRange = 3.5f;
    [SerializeField] private float sweepApproachSpeed = 9f;
    [SerializeField] private float maxApproachTime = 1.5f;
    [SerializeField] private float sweepChargeTime = 0.4f;
    [SerializeField] private float sweepDuration = 0.25f;
    [SerializeField] private float timeBetweenSweeps = 0.25f;
    [SerializeField] private float sweepArc = 140f;
    [SerializeField] private float sweepLungeSpeed = 6f;
    [SerializeField] private int sweepCount = 2;
    [SerializeField] private float sweepCooldown = 2f;

    [Header("Corrupted Roots")]
    [SerializeField] private CorruptedRoot rootPrefab;
    [SerializeField] private float rootDescendSpeed = 14f;
    [SerializeField] private float rootCastTime = 0.5f;
    [SerializeField] private float rootWarningTime = 0.8f;
    [SerializeField] private float rootActiveTime = 0.8f;
    [SerializeField] private int rootCount = 5;
    [SerializeField] private float rootSpacing = 2.5f;
    [SerializeField] private float rootRecoveryTime = 2.5f;

    [Header("Nests & Spore Pods")]
    [SerializeField] private WaspNest waspNestPrefab;
    [SerializeField] private SporePod sporePodPrefab;
    [SerializeField] private int hazardsPerSummon = 2;
    [SerializeField] private float maxNestHeight = 7f;
    [Tooltip("Horizontal distance of the first nest from the boss.")]
    [SerializeField] private float nestBossOffset = 0.5f;
    [Tooltip("Horizontal distance of the first pod from the boss.")]
    [SerializeField] private float podBossOffset = 2f;
    [SerializeField] private float minHazardSpacing = 4f;

    [Header("Fly Swarm")]
    [SerializeField] private FlySwarm flySwarmPrefab;
    [SerializeField] private int maxActiveSwarms = 2;

    [Header("Cataclysm")]
    [SerializeField] private ShadowEcho shadowEchoPrefab;
    [Range(0f, 1f)]
    [SerializeField] private float calmCataclysmChance = 0.25f;
    [SerializeField] private float cataclysmCooldown = 8f;
    [SerializeField] private float cataclysmTelegraphTime = 0.8f;
    [SerializeField] private float cataclysmRecoveryTime = 1f;
    [SerializeField] private float cataclysmRootWarningTime = 1.5f;
    [SerializeField] private float cataclysmRootActiveTime = 1f;
    [SerializeField] private float cataclysmRootSpacing = 1.2f;
    [SerializeField] private int echoWaveCount = 3;
    [SerializeField] private float timeBetweenEchoWaves = 1.8f;
    [SerializeField] private float echoWarningTime = 0.9f;
    [SerializeField] private float echoSpeed = 24f;
    [SerializeField] private float echoLaneHeight = 2.5f;

    public StalkerProwlState ProwlState { get; private set; }
    public StalkerShadowDashState ShadowDashState { get; private set; }
    public StalkerAntlerSweepState AntlerSweepState { get; private set; }
    public StalkerRootSummonState RootSummonState { get; private set; }
    public StalkerCataclysmState CataclysmState { get; private set; }

    public float SpeedMultiplier => IsAgitated ? agitatedSpeedMultiplier : 1f;
    public Bounds Arena { get; private set; }

    public float ProwlSpeed => prowlSpeed * SpeedMultiplier;
    public Vector2 AttackIntervalRange => attackIntervalRange / SpeedMultiplier;
    public float DashAttackChance => dashAttackChance;
    public bool MustSummonRoots => attacksSinceRoots >= maxAttacksBetweenRoots;

    public float DashTelegraphTime => dashTelegraphTime / SpeedMultiplier;
    public float DashAimLockTime => dashAimLockTime;
    public float DashSpeed => dashSpeed * SpeedMultiplier;
    public float DashOvershoot => dashOvershoot;
    public float TimeBetweenDashes => timeBetweenDashes / SpeedMultiplier;
    public int DashCount => IsAgitated ? agitatedDashCount : dashCount;

    public GameObject SweepHitbox => sweepHitbox;
    public float SweepTriggerRange => sweepTriggerRange;
    public float SweepApproachSpeed => sweepApproachSpeed * SpeedMultiplier;
    public float MaxApproachTime => maxApproachTime;
    public float SweepChargeTime => sweepChargeTime / SpeedMultiplier;
    public float SweepDuration => sweepDuration / SpeedMultiplier;
    public float TimeBetweenSweeps => timeBetweenSweeps / SpeedMultiplier;
    public float SweepArc => sweepArc;
    public float SweepLungeSpeed => sweepLungeSpeed * SpeedMultiplier;
    public int SweepCount => sweepCount;
    public bool CanSweep => Time.time >= nextAllowedSweepTime;

    public float RootDescendSpeed => rootDescendSpeed * SpeedMultiplier;
    public float RootCastTime => rootCastTime / SpeedMultiplier;
    public float RootRecoveryTime => rootRecoveryTime;

    public bool CanUseCataclysm => Time.time >= nextAllowedCataclysmTime && (CanUseRootEruption || CanUseEchoBarrage);
    // Agitation triggers it right away, otherwise it is only one of the possible attacks
    public bool MustUseCataclysm => CanUseCataclysm && (isCataclysmQueued || IsAgitated);
    public float CalmCataclysmChance => calmCataclysmChance;
    public bool CanUseRootEruption => rootPrefab != null;
    public bool CanUseEchoBarrage => shadowEchoPrefab != null;
    public float CataclysmTelegraphTime => cataclysmTelegraphTime;
    public float CataclysmRecoveryTime => cataclysmRecoveryTime;
    public float CataclysmRootDuration => cataclysmRootWarningTime + cataclysmRootActiveTime;
    public int EchoWaveCount => echoWaveCount;
    public float TimeBetweenEchoWaves => timeBetweenEchoWaves;

    private readonly List<StalkerHazard> spawnedHazards = new List<StalkerHazard>();
    private readonly List<FlySwarm> spawnedSwarms = new List<FlySwarm>();
    private readonly List<GameObject> spawnedAttacks = new List<GameObject>();

    private SpriteRenderer spriteRenderer;
    private Collider2D bodyCollider;
    private CameraController2D cameraController;
    private float nextAllowedSweepTime;
    private float nextAllowedCataclysmTime;
    private int attacksSinceRoots;
    private bool isCataclysmQueued;
    private bool isBossZoomActive;

    // Called by Unity when the component is first added, gives the Stalker its own base stats
    private void Reset()
    {
        maxHp = 5;
        rewardAbilities = AbilityType.Glide;
        groundLayer = LayerMask.GetMask(Layers.GROUND);
    }

    protected override void Awake()
    {
        base.Awake();

        Rb.bodyType = RigidbodyType2D.Kinematic;
        Rb.gravityScale = 0f;
        Rb.freezeRotation = true;

        bodyCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        SetVulnerable(true);

        ProwlState = new StalkerProwlState(this, StateMachine);
        DormantState = new BossDormantState(this, StateMachine, ProwlState);
        HitState = new BossHitState(this, StateMachine, ProwlState, hitStunDuration);
        ShadowDashState = new StalkerShadowDashState(this, StateMachine);
        AntlerSweepState = new StalkerAntlerSweepState(this, StateMachine);
        RootSummonState = new StalkerRootSummonState(this, StateMachine);
        CataclysmState = new StalkerCataclysmState(this, StateMachine);

        if (sweepHitbox != null)
            sweepHitbox.SetActive(false);
    }

    protected override void Start()
    {
        if (Camera.main != null)
            cameraController = Camera.main.GetComponent<CameraController2D>();

        if (arenaBounds != null)
        {
            Arena = arenaBounds.bounds;
        }
        else
        {
            Debug.LogError("[StalkerBoss] Arena Bounds is not assigned, using an area around the boss instead.", this);
            Arena = new Bounds(transform.position, new Vector3(20f, 12f, 0f));
        }

        base.Start();
        SetDormantColor();
        StateMachine.Initialize(DormantState);
    }

    public override void StartEncounter()
    {
        base.StartEncounter();
        EnableBossCameraZoom();
    }

    protected override void UpdateAgitationState(bool agitated)
    {
        // Remember it, so the strongest attack still comes when the agitation drains during another attack
        if (agitated && !IsAgitated)
            isCataclysmQueued = true;

        base.UpdateAgitationState(agitated);
        if (!IsDead && StateMachine.CurrentState == ProwlState)
        {
            RestoreDefaultColor();
        }
    }

    // ---------- Movement ----------

    public bool MoveTowards(Vector2 destination, float speed)
    {
        destination = ClampToArena(destination);
        Vector2 next = Vector2.MoveTowards(Rb.position, destination, speed * Time.fixedDeltaTime);
        Rb.MovePosition(next);
        return (destination - next).sqrMagnitude < 0.0025f;
    }

    public Vector2 ClampToArena(Vector2 position)
    {
        Vector2 extents = bodyCollider.bounds.extents;
        Vector2 min = (Vector2)Arena.min + extents;
        Vector2 max = (Vector2)Arena.max - extents;
        return new Vector2(
            min.x < max.x ? Mathf.Clamp(position.x, min.x, max.x) : Arena.center.x,
            min.y < max.y ? Mathf.Clamp(position.y, min.y, max.y) : Arena.center.y);
    }

    public Vector2 PickRoamPosition()
    {
        // Random point in the middle height of the arena, so he stays off the floor and the ceiling
        return new Vector2(
            Random.Range(Arena.min.x, Arena.max.x),
            Random.Range(Arena.min.y + Arena.size.y * 0.25f, Arena.min.y + Arena.size.y * 0.6f));
    }

    public Vector2 GetGroundedPosition()
    {
        float floorY = GetFloorY(Rb.position.x);
        return new Vector2(Rb.position.x, floorY + bodyCollider.bounds.extents.y);
    }

    public float GetFloorY(float x) => RaycastGround(x, Vector2.down, Arena.min.y);

    public float GetCeilingY(float x) => RaycastGround(x, Vector2.up, Arena.max.y);

    private float RaycastGround(float x, Vector2 direction, float fallbackY)
    {
        Vector2 origin = new Vector2(x, Arena.center.y);
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, Arena.extents.y + 1f, groundLayer);
        for (int i = 0; i < hits.Length; i++)
        {
            // Skip triggers, one-way platforms and colliders the ray starts inside of
            if (hits[i].collider.isTrigger || hits[i].collider.usedByEffector || hits[i].distance <= 0f) continue;
            return hits[i].point.y;
        }
        return fallbackY;
    }

    // ---------- Attack bookkeeping ----------

    public void RegisterAttack()
    {
        attacksSinceRoots++;
    }

    public void StartSweepCooldown()
    {
        nextAllowedSweepTime = Time.time + sweepCooldown / SpeedMultiplier;
    }

    public void ConsumeCataclysm()
    {
        isCataclysmQueued = false;
    }

    public void StartCataclysmCooldown()
    {
        nextAllowedCataclysmTime = Time.time + cataclysmCooldown;
    }

    public void AimSweep(Vector2 worldDirection, float angleOffset)
    {
        if (sweepPivot == null || worldDirection.sqrMagnitude < 0.0001f) return;

        // Local space, so the swing is mirrored together with the boss when he is flipped
        Vector2 localDirection = sweepPivot.parent.InverseTransformVector(worldDirection);
        float angle = Mathf.Atan2(localDirection.y, localDirection.x) * Mathf.Rad2Deg;
        sweepPivot.localRotation = Quaternion.Euler(0f, 0f, angle + angleOffset);
    }

    // ---------- Roots ----------

    public void SpawnRootsAroundTarget()
    {
        attacksSinceRoots = 0;
        if (rootPrefab == null || Target == null) return;

        int count = IsAgitated ? rootCount + 2 : rootCount;
        float startX = Target.position.x - (count - 1) * 0.5f * rootSpacing;
        for (int i = 0; i < count; i++)
        {
            SpawnRoot(startX + i * rootSpacing, rootWarningTime, rootActiveTime);
        }
    }

    public void SpawnRootEruption()
    {
        if (rootPrefab == null) return;

        float spacing = Mathf.Max(0.25f, cataclysmRootSpacing);
        for (float x = Arena.min.x + spacing * 0.5f; x < Arena.max.x; x += spacing)
        {
            SpawnRoot(x, cataclysmRootWarningTime, cataclysmRootActiveTime);
        }
    }

    private void SpawnRoot(float x, float warningTime, float activeTime)
    {
        if (x < Arena.min.x || x > Arena.max.x) return;

        Vector3 position = new Vector3(x, GetFloorY(x), 0f);
        CorruptedRoot root = Instantiate(rootPrefab, position, Quaternion.identity);
        root.Initialize(warningTime, activeTime);
        spawnedAttacks.Add(root.gameObject);
    }

    // ---------- Shadow echoes ----------

    public void SpawnEchoWave(bool fromLeft)
    {
        if (shadowEchoPrefab == null) return;

        int laneCount = Mathf.Max(2, Mathf.FloorToInt(Arena.size.y / Mathf.Max(0.5f, echoLaneHeight)));
        float laneHeight = Arena.size.y / laneCount;

        // One lane stays free, always the player's own lane or the one next to it, so it can be reached in time
        int playerLane = Mathf.Clamp(Mathf.FloorToInt((Target.position.y - Arena.min.y) / laneHeight), 0, laneCount - 1);
        int safeLane = Mathf.Clamp(playerLane + Random.Range(-1, 2), 0, laneCount - 1);

        float startX = fromLeft ? Arena.min.x : Arena.max.x;
        Vector2 direction = fromLeft ? Vector2.right : Vector2.left;

        for (int lane = 0; lane < laneCount; lane++)
        {
            if (lane == safeLane) continue;

            Vector2 position = new Vector2(startX, Arena.min.y + (lane + 0.5f) * laneHeight);
            ShadowEcho echo = Instantiate(shadowEchoPrefab, position, Quaternion.identity);
            echo.Initialize(direction, Arena.size.x, echoSpeed, echoWarningTime);
            spawnedAttacks.Add(echo.gameObject);
        }
    }

    // ---------- Nests, pods and swarms ----------

    public void SpawnHazards()
    {
        bool canSpawnNests = waspNestPrefab != null;
        bool canSpawnPods = sporePodPrefab != null;
        if (!canSpawnNests && !canSpawnPods) return;

        ClearUnusedHazards();

        bool spawnNests = canSpawnNests && (!canSpawnPods || Random.value < 0.5f);
        List<float> usedX = new List<float>();

        for (int i = 0; i < hazardsPerSummon; i++)
        {
            // The first one is always placed so it can hit the boss while he is recovering
            float x;
            if (i == 0)
            {
                x = PickHazardXNearBoss(spawnNests ? nestBossOffset : podBossOffset);
            }
            else if (!TryPickFreeHazardX(usedX, out x))
            {
                break;
            }

            usedX.Add(x);
            SpawnHazard(x, spawnNests);
        }
    }

    private void SpawnHazard(float x, bool isNest)
    {
        float floorY = GetFloorY(x);
        StalkerHazard hazard;
        if (isNest)
        {
            float y = Mathf.Min(GetCeilingY(x) - waspNestPrefab.SurfaceOffset, floorY + maxNestHeight);
            hazard = Instantiate(waspNestPrefab, new Vector3(x, y, 0f), Quaternion.identity);
        }
        else
        {
            float y = floorY + sporePodPrefab.SurfaceOffset;
            hazard = Instantiate(sporePodPrefab, new Vector3(x, y, 0f), Quaternion.identity);
        }

        hazard.Initialize(this);
        spawnedHazards.Add(hazard);
    }

    private float PickHazardXNearBoss(float maxOffset)
    {
        float side = Random.value < 0.5f ? -1f : 1f;
        float x = Rb.position.x + side * maxOffset;
        if (x < Arena.min.x + 1f || x > Arena.max.x - 1f)
            x = Rb.position.x - side * maxOffset;
        return x;
    }

    private bool TryPickFreeHazardX(List<float> usedX, out float x)
    {
        for (int attempt = 0; attempt < 12; attempt++)
        {
            x = Random.Range(Arena.min.x + 1f, Arena.max.x - 1f);
            bool isFree = true;
            for (int i = 0; i < usedX.Count; i++)
            {
                if (Mathf.Abs(usedX[i] - x) < minHazardSpacing)
                {
                    isFree = false;
                    break;
                }
            }
            if (isFree) return true;
        }

        x = 0f;
        return false;
    }

    public void SpawnSwarm(Vector2 position)
    {
        if (flySwarmPrefab == null || IsDead || !IsEncounterActive) return;

        spawnedSwarms.RemoveAll(swarm => swarm == null);
        if (spawnedSwarms.Count >= maxActiveSwarms) return;

        FlySwarm newSwarm = Instantiate(flySwarmPrefab, position, Quaternion.identity);
        newSwarm.Initialize(this);
        spawnedSwarms.Add(newSwarm);
    }

    // ---------- Cleanup ----------

    private void ClearUnusedHazards()
    {
        for (int i = spawnedHazards.Count - 1; i >= 0; i--)
        {
            StalkerHazard hazard = spawnedHazards[i];
            if (hazard != null && !hazard.IsTriggered)
                Destroy(hazard.gameObject);

            if (hazard == null || !hazard.IsTriggered)
                spawnedHazards.RemoveAt(i);
        }
        spawnedAttacks.RemoveAll(attack => attack == null);
    }

    private void ClearAllSpawnedObjects()
    {
        foreach (StalkerHazard hazard in spawnedHazards)
            if (hazard != null) Destroy(hazard.gameObject);
        foreach (FlySwarm swarm in spawnedSwarms)
            if (swarm != null) Destroy(swarm.gameObject);
        foreach (GameObject attack in spawnedAttacks)
            if (attack != null) Destroy(attack);

        spawnedHazards.Clear();
        spawnedSwarms.Clear();
        spawnedAttacks.Clear();
    }

    // ---------- Visuals & camera ----------

    public void SetPrototypeColor(Color color)
    {
        if (spriteRenderer != null)
            spriteRenderer.color = color;
    }

    public void RestoreDefaultColor()
    {
        // Half transparent
        SetPrototypeColor(IsAgitated ? new Color(0.8f, 0.1f, 0.2f, 0.75f) : new Color(0.2f, 0.2f, 0.35f, 0.55f));
    }

    private void SetDormantColor()
    {
        SetPrototypeColor(new Color(0.1f, 0.1f, 0.18f, 0.4f));
    }

    public override void OnHitStateEnter()
    {
        if (sweepHitbox != null) sweepHitbox.SetActive(false);
        SetPrototypeColor(Color.black);
    }

    public override void OnHitStateExit()
    {
        RestoreDefaultColor();
    }

    public void ShakeCamera()
    {
        if (cameraController != null)
            cameraController.Shake();
    }

    private void EnableBossCameraZoom()
    {
        if (isBossZoomActive) return;
        isBossZoomActive = true;

        if (cameraController != null)
            cameraController.SetBaseSize(bossCameraSize);
    }

    private void DisableBossCameraZoom()
    {
        if (!isBossZoomActive) return;
        isBossZoomActive = false;

        if (cameraController != null)
            cameraController.ResetBaseSize();
    }

    // ---------- Reset & death ----------

    public override void ResetBoss()
    {
        base.ResetBoss();
        if (IsDead) return;

        SetVulnerable(true);
        isCataclysmQueued = false;
        attacksSinceRoots = 0;
        nextAllowedSweepTime = 0f;
        nextAllowedCataclysmTime = 0f;

        if (sweepHitbox != null)
            sweepHitbox.SetActive(false);

        ClearAllSpawnedObjects();
        DisableBossCameraZoom();
        SetDormantColor();
    }

    protected override void Die()
    {
        base.Die();
        if (sweepHitbox != null) sweepHitbox.SetActive(false);
        ClearAllSpawnedObjects();
        DisableBossCameraZoom();
        SetPrototypeColor(Color.gray);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sweepTriggerRange);

        if (arenaBounds != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireCube(arenaBounds.bounds.center, arenaBounds.bounds.size);
        }
    }
}
