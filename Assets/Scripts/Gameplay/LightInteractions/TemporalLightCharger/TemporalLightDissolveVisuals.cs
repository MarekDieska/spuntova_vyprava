using UnityEngine;

// Dissolves an object while it is being charged by light and reforms it when the charge runs out.
[RequireComponent(typeof(SpriteRenderer), typeof(TemporalLightCharger))]
public class TemporalLightDissolveVisuals : MonoBehaviour
{
    [Header("Dissolve Timing")]
    [SerializeField] private float dissolveAtFullCharge = 0.7f;
    [SerializeField] private float finishDissolveSpeed = 1f;
    [SerializeField] private float reformSpeed = 1.25f;

    [Header("Per-Object Colors")]
    [ColorUsage(true, true)]
    [SerializeField] private Color edgeColor = new Color(2.5f, 1.8f, 0.4f, 1f);

    [Header("Dissolve Sound")]
    [SerializeField] private bool playDissolveSound = true;
    [SerializeField, Range(0f, 1f)] private float dissolveVolume = 0.5f;
    [SerializeField] private SpriteRenderer dissolveRenderer;

    private const string DissolveSoundPath = "Audio/ThornsChime";
    private const float DissolveSoundCooldown = 0.35f;
    private static readonly float[] DissolvePitches = { 1f, 1.1225f, 1.3348f, 1.4983f };

    private static readonly int DissolveAmountID = Shader.PropertyToID("_DissolveAmount");
    private static readonly int DissolveColorID = Shader.PropertyToID("_DissolveColor");

    private static AudioClip dissolveSound;
    // Shared by all objects, so the sounds do not stack when more of them dissolve at once
    private static float lastDissolveSoundTime = float.NegativeInfinity;

    private SpriteRenderer sr;
    private TemporalLightCharger charger;
    private MaterialPropertyBlock propBlock;
    private AudioSource dissolveAudio;

    private bool isFullyCharged = false;
    private bool isReforming = false;
    private float currentDissolve = 0f;

    private void Awake()
    {
        sr = dissolveRenderer != null ? dissolveRenderer : GetComponent<SpriteRenderer>();
        charger = GetComponent<TemporalLightCharger>();
        propBlock = new MaterialPropertyBlock();

        ApplyProperties(0f);

        if (playDissolveSound)
        {
            if (dissolveSound == null)
            {
                dissolveSound = Resources.Load<AudioClip>(DissolveSoundPath);
            }
            dissolveAudio = gameObject.AddComponent<AudioSource>();
            dissolveAudio.playOnAwake = false;
            dissolveAudio.spatialBlend = 0f;
        }
    }

    private void OnEnable()
    {
        charger.OnChargeProgressAction += UpdateVisuals;
        charger.OnChargeStateChangedAction += HandleChargeStateChanged;
    }

    private void OnDisable()
    {
        charger.OnChargeProgressAction -= UpdateVisuals;
        charger.OnChargeStateChangedAction -= HandleChargeStateChanged;
    }

    private void Update()
    {
        if (isFullyCharged && currentDissolve < 1f)
        {
            currentDissolve = Mathf.MoveTowards(currentDissolve, 1f, finishDissolveSpeed * Time.deltaTime);
            ApplyProperties(currentDissolve);
        }
        else if (isReforming)
        {
            currentDissolve = Mathf.MoveTowards(currentDissolve, 0f, reformSpeed * Time.deltaTime);
            ApplyProperties(currentDissolve);

            if (currentDissolve <= 0f)
                isReforming = false;
        }
    }

    private void HandleChargeStateChanged(bool charged)
    {
        if (charged && !isFullyCharged)
        {
            PlayDissolveSound();
        }
        isFullyCharged = charged;
        isReforming = !charged;
    }

    private void PlayDissolveSound()
    {
        if (dissolveAudio == null || dissolveSound == null) return;
        if (Time.time - lastDissolveSoundTime < DissolveSoundCooldown) return;

        lastDissolveSoundTime = Time.time;
        dissolveAudio.pitch = DissolvePitches[Random.Range(0, DissolvePitches.Length)];
        dissolveAudio.PlayOneShot(dissolveSound, dissolveVolume * SoundSettings.GetVolume(SoundChannel.Player));
    }

    private void UpdateVisuals(float progressPercentage)
    {
        if (isFullyCharged) return;

        float target = progressPercentage * dissolveAtFullCharge;
        // Charging again during the reform must not make the object suddenly more solid
        if (isReforming && target < currentDissolve) return;

        isReforming = false;
        currentDissolve = target;
        ApplyProperties(currentDissolve);
    }

    private void ApplyProperties(float amount)
    {
        // Property block changes the shader values per object without creating a new material instance
        sr.GetPropertyBlock(propBlock);
        propBlock.SetFloat(DissolveAmountID, amount);
        propBlock.SetColor(DissolveColorID, edgeColor);
        sr.SetPropertyBlock(propBlock);
    }
}
