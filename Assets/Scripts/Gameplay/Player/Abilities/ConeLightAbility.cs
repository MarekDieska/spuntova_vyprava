using UnityEngine;
using UnityEngine.InputSystem;

// Flashlight cone that points at the mouse or in the direction of the right gamepad stick.
public class ConeLightAbility : BaseLightAbility
{
    [Header("Cone Settings")]
    [SerializeField] private float rotationOffset = -90f;
    [SerializeField] private float stickDeadzone = 0.25f;
    [SerializeField] AudioClip fireSound;

    private bool usingStick;
    AudioSource fireSource;

    protected override void Awake()
    {
        base.Awake();

        if (fireSound == null)
        {
            return;
        }

        fireSource = gameObject.AddComponent<AudioSource>();
        fireSource.playOnAwake = false;
        fireSource.loop = true;
        fireSource.clip = fireSound;
    }

    protected override void ToggleLightVisuals(bool isActive)
    {
        base.ToggleLightVisuals(isActive);

        if (fireSource == null)
        {
            return;
        }

        if (isActive == true && IsShining == true)
        {
            fireSource.volume = SoundSettings.GetVolume(SoundChannel.Player);
            fireSource.Play();
        }
        else
        {
            fireSource.Stop();
        }
    }

    protected override void UpdateLightBehavior(Vector3 mouseWorldPos)
    {
        if (abilityLight == null) return;

        Vector2 stick = Gamepad.current != null ? Gamepad.current.rightStick.ReadValue() : Vector2.zero;

        if (stick.magnitude > stickDeadzone)
        {
            usingStick = true;
            AimDirection = stick;
        }
        // The last used device controls the aim, the mouse takes over again after it moves
        else if (Mouse.current != null && Mouse.current.delta.ReadValue() != Vector2.zero)
        {
            usingStick = false;
        }

        if (!usingStick)
            AimDirection = mouseWorldPos - transform.position;

        float angle = Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg;
        Transform lightTransform = abilityLight.transform;
        // The player is flipped by a negative scale, this cancels it so the cone is not mirrored
        if (lightTransform.lossyScale.x < 0f)
        {
            Vector3 scale = lightTransform.localScale;
            scale.x = -scale.x;
            lightTransform.localScale = scale;
        }
        lightTransform.rotation = Quaternion.Euler(0, 0, angle + rotationOffset);
    }
}
