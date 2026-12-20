using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public event Action<int, int, int> OnHealthChangedAction; //<current, max, deltaChange>
    public event Action OnDeathAction;
    [SerializeField] int maxHp = 3;

    int currentHp;
    bool isInvincible = false;
    Vector2 currentRespawnPosition;
    CameraController2D cameraController;
    PlayerInput playerInput;
    PlayerMovement playerMovement;
    Rigidbody2D rb;
    AudioSource damageAudio;
    BaseLightAbility[] lightAbilities;
    GrappleAbility grapple;

    void Awake()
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

    void Start()
    {
        if (OnHealthChangedAction != null)
        {
            OnHealthChangedAction.Invoke(currentHp, maxHp, 0);
        }
        currentRespawnPosition = transform.position;
    }

    public void TakeDamage(int amount)
    {
        if (isInvincible == true || currentHp <= 0)
        {
            return;
        }

        currentHp = currentHp - amount;
        if (currentHp < 0)
        {
            currentHp = 0;
        }

        if (amount > 0 && damageAudio.clip != null)
        {
            damageAudio.PlayOneShot(damageAudio.clip, 1.2f * SoundSettings.GetVolume(SoundChannel.Player));
        }

        if (OnHealthChangedAction != null)
        {
            OnHealthChangedAction.Invoke(currentHp, maxHp, amount);
        }

        if (currentHp == 0)
        {
            HandleDeath();
        }
    }

    void HandleDeath()
    {
        if (grapple != null)
        {
            grapple.Detach();
        }
        SetPlayerControlEnabled(false);
        RefillLightEnergy();

        if (OnDeathAction != null)
        {
            OnDeathAction.Invoke();
        }
    }

    void SetPlayerControlEnabled(bool state)
    {
        playerInput.enabled = state;
        playerMovement.enabled = state;

        rb.linearVelocity = Vector2.zero;
        rb.simulated = state;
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
        if (grapple != null)
        {
            grapple.Detach();
        }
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
        if (OnHealthChangedAction != null)
        {
            OnHealthChangedAction.Invoke(currentHp, maxHp, 0);
        }

        transform.position = currentRespawnPosition;
        ResetRespawnObjects();
        SetPlayerControlEnabled(true);

        if (cameraController != null)
        {
            cameraController.RespawnTransition();
        }
    }

    void ResetRespawnObjects()
    {
        RefillLightEnergy();

        TemporalLightCharger[] chargers = FindObjectsByType<TemporalLightCharger>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        for (int i = 0; i < chargers.Length; i++)
        {
            chargers[i].ResetCharger();
        }

        BreakablePlatform[] platforms = FindObjectsByType<BreakablePlatform>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        for (int i = 0; i < platforms.Length; i++)
        {
            platforms[i].ResetPlatform();
        }

        GrapplePoint[] points = FindObjectsByType<GrapplePoint>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        for (int i = 0; i < points.Length; i++)
        {
            points[i].ResetPosition();
        }
    }

    void RefillLightEnergy()
    {
        for (int i = 0; i < lightAbilities.Length; i++)
        {
            lightAbilities[i].RefillEnergy();
        }
    }

    public void SetMaxHealth(int newHp)
    {
        maxHp = newHp;
        currentHp = maxHp;
        if (OnHealthChangedAction != null)
        {
            OnHealthChangedAction.Invoke(currentHp, maxHp, 0);
        }
    }

    [SerializeField] int hpAdjust = 1;
    //SIMULATE DIFFUCULTY CHANGE IF WORKS
    [ContextMenu("Trigger Max Health Adjustment")]
    public void ChangeHealth() => SetMaxHealth(hpAdjust);
}
