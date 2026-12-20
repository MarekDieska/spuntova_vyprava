using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Shared base of the player's lights: energy, overheating, low energy flicker and aiming.
[RequireComponent(typeof(PlayerInput))]
public abstract class BaseLightAbility : MonoBehaviour
{
    public event Action<float, float, float, bool> OnEnergyChangedAction; //<currentEnergy, maxEnergy, lowEnergyThreshold, IsOverheated>
    [Header("Light Component")]
    [SerializeField] protected Light2D abilityLight;
    [SerializeField] protected Collider2D lightCollider;
    [Header("Energy Settings")]
    [SerializeField] protected float maxEnergy = 100f;
    [SerializeField] protected float depleteRate = 20f;
    [SerializeField] protected float rechargeRate = 15f;
    [SerializeField] protected float minimumEnergyToRestart = 100f;
    [SerializeField] private bool useUnlimitedEnergy = false;
    [Header("Low Light Flicker")]
    [SerializeField] private float lowEnergyThreshold = 0.25f;
    [SerializeField] private float minFlickerIntensityMultiplier = 0.2f;
    [SerializeField] private float flickerSpeed = 20f;

    protected PlayerInput input;
    protected Camera mainCamera;
    protected float currentEnergy;
    protected bool isLightActive;
    protected bool isOverheated;

    private float baseLightIntensity = 1f;
    private float flickerRandomValue;

    public bool IsShining
    {
        get
        {
            return isActiveAndEnabled && abilityLight != null && abilityLight.isActiveAndEnabled;
        }
    }
    public Vector2 AimDirection { get; protected set; }

    protected virtual void Awake()
    {
        input = GetComponent<PlayerInput>();
        mainCamera = Camera.main;
        currentEnergy = maxEnergy;
        // Random position in the noise, so the lights do not flicker in the same way
        flickerRandomValue = UnityEngine.Random.Range(0f, 100f);

        if (abilityLight != null)
        {
            baseLightIntensity = abilityLight.intensity;
            abilityLight.enabled = false;
        }
        if (lightCollider != null)
            lightCollider.enabled = false;
    }

    protected virtual void OnEnable()
    {
        OnEnergyChangedAction?.Invoke(currentEnergy, maxEnergy, lowEnergyThreshold, isOverheated);
    }
    protected virtual void OnDisable()
    {
        if (isLightActive)
        {
            TurnOffLight();
        }
    }
    protected virtual void Update()
    {
        HandleInputAndEnergy();

        if (isLightActive)
        {
            Vector3 mousePos = GetMouseWorldPosition();
            UpdateLightBehavior(mousePos);
            UpdateLowEnergyFlicker();
        }
    }

    private void HandleInputAndEnergy()
    {
        float previousEnergy = currentEnergy;
        bool previousOverheated = isOverheated;

        if (useUnlimitedEnergy)
        {
            currentEnergy = maxEnergy;
            isOverheated = false;
        }
        bool wantsToUseLight = input.isActiveAndEnabled && input.LightHeld && isOverheated == false;

        if (wantsToUseLight && currentEnergy > 0f)
        {
            if (!isLightActive)
            {
                isLightActive = true;
                ToggleLightVisuals(true);
            }

            if (!useUnlimitedEnergy)
            {
                currentEnergy -= depleteRate * Time.deltaTime;

                if (currentEnergy <= 0f)
                {
                    currentEnergy = 0f;
                    // The light cannot be used again until the energy recharges to minimumEnergyToRestart
                    isOverheated = true;
                    TurnOffLight();
                }
            }
        }
        else
        {
            if (isLightActive) TurnOffLight();

            if (!useUnlimitedEnergy && currentEnergy < maxEnergy)
            {
                float rate = rechargeRate;

                if (isOverheated == true)
                {
                    rate = rechargeRate * 1.125f;
                }

                currentEnergy = Mathf.Min(currentEnergy + rate * Time.deltaTime, maxEnergy);

                if (isOverheated && currentEnergy >= minimumEnergyToRestart)
                {
                    isOverheated = false;
                }
            }
        }

        if (!Mathf.Approximately(currentEnergy, previousEnergy) || isOverheated != previousOverheated)
        {
            OnEnergyChangedAction?.Invoke(currentEnergy, maxEnergy, lowEnergyThreshold, isOverheated);
        }
    }
    private void UpdateLowEnergyFlicker()
    {
        if (abilityLight == null) return;

        float energyRatio = GetEnergyPercentage();
        if (energyRatio <= lowEnergyThreshold && !useUnlimitedEnergy)
        {
            // Perlin noise changes smoothly, so it looks like a dying light and not like random blinking
            float noise = Mathf.PerlinNoise(flickerRandomValue, Time.time * flickerSpeed);
            // The less energy is left, the deeper the light drops
            float urgency = 1f - (energyRatio / lowEnergyThreshold);
            float minMult = Mathf.Lerp(0.75f, minFlickerIntensityMultiplier, urgency);
            float intensityMult = Mathf.Lerp(minMult, 1f, noise);

            abilityLight.intensity = baseLightIntensity * intensityMult;
        }
        else if (!Mathf.Approximately(abilityLight.intensity, baseLightIntensity))
        {
            abilityLight.intensity = baseLightIntensity;
        }
    }
    private void TurnOffLight()
    {
        isLightActive = false;
        if (abilityLight != null)
            abilityLight.intensity = baseLightIntensity;
        ToggleLightVisuals(false);
    }
    protected virtual void ToggleLightVisuals(bool isActive)
    {
        if (abilityLight != null)
            abilityLight.enabled = isActive;
        if (lightCollider != null)
            lightCollider.enabled = isActive;
    }

    private Vector3 GetMouseWorldPosition()
    {
        if (mainCamera == null) return Vector3.zero;

        Vector2 mouseScreenPosition = input.MouseScreenPosition;
        // ScreenToWorldPoint needs the distance from the camera to the game plane
        float cameraDistance = Mathf.Abs(mainCamera.transform.position.z);

        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, cameraDistance)
        );
        mouseWorldPosition.z = 0f;

        return mouseWorldPosition;
    }

    protected abstract void UpdateLightBehavior(Vector3 mouseWorldPos);

    public void RefillEnergy()
    {
        currentEnergy = maxEnergy;
        isOverheated = false;
        if (isActiveAndEnabled == true && OnEnergyChangedAction != null)
        {
            OnEnergyChangedAction.Invoke(currentEnergy, maxEnergy, lowEnergyThreshold, isOverheated);
        }
    }

    public float GetCurrentEnergy() => currentEnergy;
    public float GetEnergyPercentage() => maxEnergy > 0f ? currentEnergy / maxEnergy : 0f;
    public float GetLowEnergyThreshold() => lowEnergyThreshold;
    public bool IsOverheated() => isOverheated;
}
