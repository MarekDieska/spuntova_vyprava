using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public event Action<int, int, int> OnHealthChangedAction; //<current, max, deltaChange>
    public event Action OnDeathAction;
    [SerializeField] private int maxHp = 3;

    private int currentHp;
    private bool isInvincible = false;
    private Vector2 currentRespawnPosition;
    private CameraController2D cameraController;
    private PlayerInput playerInput;
    private PlayerMovement playerMovement;
    private Rigidbody2D rb;
    private AudioSource damageAudio;
    private BaseLightAbility[] lightAbilities;
    private GrappleAbility grapple;

    private void Awake()
    {
        currentHp = maxHp;
        if (Camera.main != null)
        {
            cameraController = Camera.main.GetComponent<CameraController2D>();
        }
        playerInput = GetComponent<PlayerInput>();
        playerMovement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
        damageAudio = gameObject.AddComponent<AudioSource>();
        damageAudio.playOnAwake = false;
        damageAudio.spatialBlend = 0f;
        damageAudio.clip = Resources.Load<AudioClip>("Audio/DoubleHit");
        lightAbilities = GetComponents<BaseLightAbility>();
        grapple = GetComponent<GrappleAbility>();
    }
    private void Start()
    {
        OnHealthChangedAction?.Invoke(currentHp, maxHp, 0);
        currentRespawnPosition = transform.position;
    }
    public void TakeDamage(int amount)
    {
        if (isInvincible || currentHp <= 0) return;

        currentHp = Mathf.Max(0, currentHp - amount);
        if (amount > 0 && damageAudio.clip != null)
            damageAudio.PlayOneShot(damageAudio.clip, 1.2f * SoundSettings.GetVolume(SoundChannel.Player));

        OnHealthChangedAction?.Invoke(currentHp, maxHp, amount);
        if (currentHp == 0)
        {
            OnDeathAction?.Invoke();
            HandleDeath();
        }
    }
    private void HandleDeath()
    {
        if (grapple != null) grapple.Detach();
        SetPlayerControlEnabled(false);
        RefillLightEnergy();
        OnDeathAction?.Invoke();
    }
    private void SetPlayerControlEnabled(bool enabled)
    {
        playerInput.enabled = enabled;
        playerMovement.enabled = enabled;

        rb.linearVelocity = Vector2.zero;
        rb.simulated = enabled;
    }
    public void SetInvincible(bool state)
    {
        isInvincible = state;
    }
    public void SetRespawnPoint(Vector2 newPosition)
    {
        currentRespawnPosition = newPosition;
    }
    public void Respawn()
    {
        if (grapple != null) grapple.Detach();
        transform.position = currentRespawnPosition;
        ResetRespawnObjects();
        if (cameraController != null)
        {
            cameraController.RespawnTransition();
        }
    }
    public void RespawnAfterDeath()
    {
        currentHp = maxHp;
        isInvincible = false;
        OnHealthChangedAction?.Invoke(currentHp, maxHp, 0);

        transform.position = currentRespawnPosition;
        ResetRespawnObjects();
        SetPlayerControlEnabled(true);

        if (cameraController != null)
        {
            cameraController.RespawnTransition();
        }
    }

    private void ResetRespawnObjects()
    {
        RefillLightEnergy();

        foreach (var charger in FindObjectsByType<TemporalLightCharger>(
            FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            charger.ResetCharger();
        }

        foreach (var platform in FindObjectsByType<BreakablePlatform>(
            FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            platform.ResetPlatform();
        }

        foreach (var point in FindObjectsByType<GrapplePoint>(
            FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            point.ResetPosition();
        }
    }

    private void RefillLightEnergy()
    {
        foreach (var ability in lightAbilities)
            ability.RefillEnergy();
    }

    public void SetMaxHealth(int newHp)
    {
        maxHp = newHp;
        currentHp = maxHp;
        OnHealthChangedAction?.Invoke(currentHp, maxHp, 0);
    }

    [SerializeField] private int hpAdjust = 1;
    //SIMULATE DIFFUCULTY CHANGE IF WORKS
    [ContextMenu("Trigger Max Health Adjustment")]
    public void ChangeHealth() => SetMaxHealth(hpAdjust);
}
