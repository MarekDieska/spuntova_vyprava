using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] PlayerMovement target;
    [SerializeField] Vector2 offset = new Vector2(0f, 1f);

    [Header("Follow")]
    [SerializeField] float horizontalSmoothTime = 0.35f;
    [SerializeField] float verticalSmoothTime = 0.6f;
    [SerializeField] float lookAhead = 1.5f;
    [SerializeField] float lookAheadSmoothTime = 0.3f;
    [SerializeField] float jumpFollowHeight = 4f;
    [SerializeField, Range(0.2f, 1f)] float safeArea = 0.8f;

    [Header("Fall")]
    [SerializeField] float longFallDistance = 8f;
    [SerializeField] float fallLookAhead = 1.5f;

    [Header("Zoom")]
    [SerializeField, Min(0.1f)] float size = 8f;
    [SerializeField, Range(0f, 1f)] float runZoomOut = 0.2f;
    [SerializeField, Range(0f, 1f)] float fallZoomOut = 0.1f;
    [SerializeField] float zoomOutTime = 1.2f;
    [SerializeField] float zoomInTime = 2f;

    [Header("Bounds")]
    [SerializeField] BoxCollider2D levelBounds = null;
    [SerializeField] BoxCollider2D fallZone;
    [SerializeField] BoxCollider2D caveTrigger;
    [SerializeField] Sprite caveImage;

    const float ShakeDuration = 0.2f;
    const float MoveThreshold = 1f;
    const float TurnDelay = 0.15f;
    const float FallSmoothTime = 0.2f;
    const float FallBlendTime = 0.5f;
    const float CatchUpStart = 0.5f;
    const float CatchUpStrength = 0.6f;
    const string SwooshSoundPath = "Audio/SectionSwoosh";

    Camera cam;
    AudioSource swooshAudio;
    Rigidbody2D body;
    float anchorY;
    float peakY;
    float facing = 1f;
    float turnTimer;
    float lookAheadX;
    float lookAheadVelocity;
    float fallWeight;
    float sizeVelocity;
    Vector2 followVelocity;
    Vector3 transitionStart;
    float transitionTime;
    float transitionDuration;
    bool horizontalLocked;
    bool wasHorizontalFrozen;
    float shakeTime;
    Vector3 shakeOffset;
    float defaultSize;
    SpriteRenderer caveBackground;
    bool inCave;

    public BoxCollider2D LevelBounds
    {
        get
        {
            return levelBounds;
        }
    }

    public float SectionChangeProgress
    {
        get
        {
            if (transitionDuration > 0f)
            {
                return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(transitionTime / transitionDuration));
            }

            return 1f;
        }
    }

    void Reset()
    {
        target = FindAnyObjectByType<PlayerMovement>();
    }

    void Awake()
    {
        cam = GetComponent<Camera>();
        if (levelBounds != null)
        {
            levelBounds.isTrigger = true;
        }
        swooshAudio = gameObject.AddComponent<AudioSource>();
        swooshAudio.playOnAwake = false;
        swooshAudio.clip = Resources.Load<AudioClip>(SwooshSoundPath);
        defaultSize = size;
        if (fallZone != null)
        {
            CreateCaveBackground();
        }
    }

    void Start()
    {
        if (target == null)
        {
            target = FindAnyObjectByType<PlayerMovement>();
        }
        if (target == null)
        {
            Debug.LogError("CameraController2D has no PlayerController2D to follow.", this);
            enabled = false;
            return;
        }
        body = target.GetComponent<Rigidbody2D>();
        Snap();
    }

    public void Snap()
    {
        transform.position -= shakeOffset;
        shakeOffset = Vector3.zero;
        UnlockHorizontalMovement();
        if (target == null || cam == null)
        {
            return;
        }

        Vector2 player = target.transform.position;
        anchorY = player.y;
        peakY = player.y;
        lookAheadX = facing * lookAhead;
        lookAheadVelocity = 0f;
        sizeVelocity = 0f;
        fallWeight = 0f;
        turnTimer = 0f;
        followVelocity = Vector2.zero;
        transitionTime = 0f;
        transitionDuration = 0f;

        cam.orthographicSize = Mathf.Min(size, MaxSizeInBounds());
        transform.position = ClampToBounds(DesiredPosition(player));
    }

    public void RespawnTransition()
    {
        anchorY = target.transform.position.y;
        peakY = target.transform.position.y;
        fallWeight = 0f;
        ChangeSection(levelBounds, 0.5f);
    }

    public void ChangeSection(BoxCollider2D newBounds, float duration)
    {
        if (newBounds != levelBounds && duration > 0f)
        {
            swooshAudio.volume = SoundSettings.GetVolume(SoundChannel.Player);
            swooshAudio.Play();
        }
        levelBounds = newBounds;
        transitionStart = transform.position - shakeOffset;
        transitionTime = 0f;
        transitionDuration = duration;
        followVelocity = Vector2.zero;

        if (duration <= 0f && levelBounds != null)
        {
            target.SetLeftBoundary(levelBounds.bounds.min.x);
        }

        if (duration > 0f && body != null && horizontalLocked == false)
        {
            wasHorizontalFrozen = (body.constraints & RigidbodyConstraints2D.FreezePositionX) != 0;
            body.constraints |= RigidbodyConstraints2D.FreezePositionX;
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            horizontalLocked = true;
        }
    }

    void OnDisable()
    {
        transform.position -= shakeOffset;
        shakeOffset = Vector3.zero;
        shakeTime = 0f;
        UnlockHorizontalMovement();
    }

    public void Shake()
    {
        shakeTime = ShakeDuration;
    }

    void ApplyShake()
    {
        float strength = shakeTime / ShakeDuration;
        float phase = (1f - strength) * Mathf.PI;
        float shakeSize = cam.orthographicSize * 0.03f * strength;

        shakeOffset = new Vector3(Mathf.Cos(phase * 6f) * shakeSize, Mathf.Sin(phase * 8f) * 0.6f * shakeSize, 0f);
        shakeTime = shakeTime - Time.deltaTime;

        if (shakeTime < 0f)
        {
            shakeTime = 0f;
        }

        transform.position += shakeOffset;
    }

    void UnlockHorizontalMovement()
    {
        if (horizontalLocked && body != null)
        {
            if (wasHorizontalFrozen == false)
            {
                body.constraints &= ~RigidbodyConstraints2D.FreezePositionX;
            }
            horizontalLocked = false;
        }
    }

    void LateUpdate()
    {
        transform.position -= shakeOffset;
        shakeOffset = Vector3.zero;
        float dt = Time.deltaTime;
        if (target == null || dt <= 0f)
        {
            return;
        }

        Vector2 player = target.transform.position;
        Vector2 velocity = body.linearVelocity;

        UpdateAnchor(player);
        UpdateLookAhead(velocity.x, dt);
        UpdateFall(player, velocity.y, dt);
        UpdateZoom(player, velocity.x);
        UpdateCave(player);

        if (transitionTime < transitionDuration)
        {
            transitionTime = transitionTime + dt;
            float progress = transitionTime / transitionDuration;
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);
            Vector3 destination = ClampToBounds(DesiredPosition(player));

            transform.position = Vector3.Lerp(transitionStart, destination, smoothProgress);
            ApplyShake();
            if (transitionTime >= transitionDuration)
            {
                UnlockHorizontalMovement();
                if (levelBounds != null)
                {
                    target.SetLeftBoundary(levelBounds.bounds.min.x);
                }
            }
            return;
        }

        UnlockHorizontalMovement();
        Follow(player);
        ApplyShake();
    }

    void UpdateAnchor(Vector2 player)
    {
        if (target.IsGrounded || target.IsWallSliding)
        {
            anchorY = player.y;
            peakY = player.y;
        }
        else if (player.y < anchorY)
        {
            anchorY = player.y;
        }
        else if (player.y > anchorY + jumpFollowHeight)
        {
            anchorY = player.y - jumpFollowHeight;
        }
        peakY = Mathf.Max(peakY, player.y);
    }

    void UpdateLookAhead(float velocityX, float dt)
    {
        float direction = facing;

        if (Mathf.Abs(velocityX) > MoveThreshold)
        {
            direction = Mathf.Sign(velocityX);
        }

        if (direction != facing)
        {
            turnTimer = turnTimer + dt;
        }
        else
        {
            turnTimer = 0f;
        }

        if (turnTimer >= TurnDelay)
        {
            facing = direction;
            turnTimer = 0f;
        }

        float desired = facing * lookAhead;

        if (target.IsWallSliding)
        {
            desired = 0f;
        }

        lookAheadX = Mathf.SmoothDamp(lookAheadX, desired, ref lookAheadVelocity, lookAheadSmoothTime);
    }

    void UpdateFall(Vector2 player, float velocityY, float dt)
    {
        float fallen = peakY - player.y;
        float desired = Mathf.InverseLerp(longFallDistance * 0.3f, longFallDistance, fallen);
        float speed = Mathf.InverseLerp(4f, 14f, -velocityY);
        float screen = Mathf.InverseLerp(0.1f, safeArea, (transform.position.y - player.y) / cam.orthographicSize);

        if (velocityY < 0f && target.IsGrounded == false)
        {
            desired = Mathf.Max(desired, Mathf.Max(speed * 0.7f, screen));
        }
        else
        {
            desired = 0f;
        }

        fallWeight = Mathf.MoveTowards(fallWeight, desired, dt / FallBlendTime);
    }

    void UpdateZoom(Vector2 player, float velocityX)
    {
        float moving = Mathf.InverseLerp(MoveThreshold, 8f, Mathf.Abs(velocityX)) * runZoomOut;
        float zoomOut = Mathf.Max(moving, fallWeight * fallZoomOut);
        if (fallZone != null && fallZone.OverlapPoint(player))
        {
            zoomOut = Mathf.Max(zoomOut, 0.45f);
        }
        float desired = Mathf.Min(size * (1f + zoomOut), MaxSizeInBounds());
        float smoothTime = zoomInTime;

        if (desired > cam.orthographicSize)
        {
            smoothTime = zoomOutTime;
        }

        cam.orthographicSize = Mathf.SmoothDamp(cam.orthographicSize, desired, ref sizeVelocity, smoothTime);
    }

    /* Tato funkcia bola generovana AI, išlo o velmi malu bezvyznamnu kozmeticku upravu, ktora meni len jeden usek v hre, kde som myslel ze to pomoze atmosfere*/
    void CreateCaveBackground()
    {
        Texture2D texture = new Texture2D(1, 2);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixel(0, 0, new Color(0.03f, 0.02f, 0.06f));
        texture.SetPixel(0, 1, new Color(0.16f, 0.13f, 0.27f));
        texture.Apply();

        GameObject background = new GameObject("CaveBackground");
        background.transform.SetParent(transform, false);
        background.transform.localPosition = new Vector3(0f, 0f, 10f);
        caveBackground = background.AddComponent<SpriteRenderer>();
        caveBackground.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default"));
        caveBackground.sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 2f), new Vector2(0.5f, 0.5f), 2f);
        caveBackground.sortingOrder = -50;
        caveBackground.color = Color.clear;
    }

    /* Tato funkcia bola generovana AI, išlo o velmi malu bezvyznamnu kozmeticku upravu, ktora meni len jeden usek v hre, kde som myslel ze to pomoze atmosfere*/
    void UpdateCave(Vector2 player)
    {
        if (caveBackground == null)
        {
            return;
        }

        if (caveTrigger != null && caveTrigger.OverlapPoint(player))
        {
            inCave = true;
        }

        if (levelBounds != null && levelBounds.bounds.Intersects(fallZone.bounds) == false)
        {
            inCave = true;
        }

        float alpha = 1f;

        if (inCave == false)
        {
            alpha = Mathf.InverseLerp(fallZone.bounds.max.y, fallZone.bounds.center.y, player.y);
        }

        caveBackground.color = new Color(1f, 1f, 1f, alpha);

        float height = cam.orthographicSize * 2f + 1f;
        if (inCave && caveImage != null)
        {
            caveBackground.sprite = caveImage;
            float scale = Mathf.Max(height * cam.aspect / caveImage.bounds.size.x, height / caveImage.bounds.size.y);
            caveBackground.transform.localScale = new Vector3(scale, scale, 1f);
        }
        else
        {
            caveBackground.transform.localScale = new Vector3(height * cam.aspect * 2f, height, 1f);
        }
    }

    void Follow(Vector2 player)
    {
        Vector3 desired = ClampToBounds(DesiredPosition(player));
        Vector3 position = transform.position;
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float horizontalTime = horizontalSmoothTime * CatchUp(player.x - position.x, halfWidth);
        float verticalTime = Mathf.Lerp(verticalSmoothTime, FallSmoothTime, fallWeight) * CatchUp(player.y - position.y, halfHeight);
        position.x = Mathf.SmoothDamp(position.x, desired.x, ref followVelocity.x, horizontalTime);
        position.y = Mathf.SmoothDamp(position.y, desired.y, ref followVelocity.y, verticalTime);

        float maxX = halfWidth * safeArea;
        float maxY = halfHeight * safeArea;
        position.x = Mathf.Clamp(position.x, player.x - maxX, player.x + maxX);
        position.y = Mathf.Clamp(position.y, player.y - maxY, player.y + maxY);

        transform.position = ClampToBounds(position);
    }

    float CatchUp(float distance, float halfScreen)
    {
        float t = Mathf.InverseLerp(safeArea * CatchUpStart, safeArea, Mathf.Abs(distance) / halfScreen);
        return 1f - CatchUpStrength * t;
    }

    Vector3 DesiredPosition(Vector2 player)
    {
        float x = player.x + offset.x + lookAheadX;
        float y = anchorY + offset.y - fallWeight * fallLookAhead;
        if (fallZone != null && fallZone.OverlapPoint(player))
        {
            y = player.y - 2.2f +Mathf.Min(0f, body.linearVelocity.y) * FallSmoothTime;
        }
        return new Vector3(x, y, transform.position.z);
    }

    float MaxSizeInBounds()
    {
        if (levelBounds == null)
        {
            return float.PositiveInfinity;
        }

        Bounds b = levelBounds.bounds;
        return Mathf.Min(b.extents.y, b.extents.x / cam.aspect);
    }

    Vector3 ClampToBounds(Vector3 position)
    {
        if (levelBounds == null)
        {
            return position;
        }

        Bounds b = levelBounds.bounds;
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        position.x = ClampAxis(position.x, b.min.x + halfWidth, b.max.x - halfWidth);
        position.y = ClampAxis(position.y, b.min.y + halfHeight, b.max.y - halfHeight);
        return position;
    }

    static float ClampAxis(float value, float min, float max)
    {
        if (min > max)
        {
            return (min + max) * 0.5f;
        }

        return Mathf.Clamp(value, min, max);
    }

    public void SetBaseSize(float newSize)
    {
        size = Mathf.Max(0.1f, newSize);
    }
    public void ResetBaseSize()
    {
        size = defaultSize;
    }
}
