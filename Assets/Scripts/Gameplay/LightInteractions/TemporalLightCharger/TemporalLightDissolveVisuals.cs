using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(TemporalLightCharger))]
public class TemporalLightDissolveVisuals : MonoBehaviour
{
    [Header("Dissolve Timing")]
    [SerializeField] float dissolveAtFullCharge = 0.7f;
    [SerializeField] float finishDissolveSpeed = 1f;
    [SerializeField] float reformSpeed = 1.25f;

    [Header("Per-Object Colors")]
    [ColorUsage(true, true)]
    [SerializeField] Color edgeColor = new Color(2.5f, 1.8f, 0.4f, 1f);

    [Header("Dissolve Sound")]
    [SerializeField] bool playDissolveSound = true;
    [SerializeField, Range(0f, 1f)] float dissolveVolume = 0.5f;
    [SerializeField] SpriteRenderer dissolveRenderer;

    const string DissolveSoundPath = "Audio/ThornsChime";
    const float DissolveSoundCooldown = 0.35f;
    static readonly float[] DissolvePitches = { 1f, 1.1225f, 1.3348f, 1.4983f };

    static readonly int DissolveAmountID = Shader.PropertyToID("_DissolveAmount");
    static readonly int DissolveColorID = Shader.PropertyToID("_DissolveColor");

    static AudioClip dissolveSound;
    static float lastDissolveSoundTime = -100f;

    SpriteRenderer sr;
    TemporalLightCharger charger;
    MaterialPropertyBlock propBlock;
    AudioSource dissolveAudio;

    bool isFullyCharged = false;
    bool isReforming = false;
    float currentDissolve = 0f;

    void Awake()
    {
        sr = dissolveRenderer;

        if (sr == null)
        {
            sr = GetComponent<SpriteRenderer>();
        }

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

    void OnEnable()
    {
        charger.OnChargeProgressAction += UpdateVisuals;
        charger.OnChargeStateChangedAction += HandleChargeStateChanged;
    }

    void OnDisable()
    {
        charger.OnChargeProgressAction -= UpdateVisuals;
        charger.OnChargeStateChangedAction -= HandleChargeStateChanged;
    }

    void Update()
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
            {
                isReforming = false;
            }
        }
    }

    void HandleChargeStateChanged(bool charged)
    {
        if (charged && isFullyCharged == false)
        {
            PlayDissolveSound();
        }
        isFullyCharged = charged;
        isReforming = charged == false;
    }

    void PlayDissolveSound()
    {
        if (dissolveAudio == null || dissolveSound == null)
        {
            return;
        }

        if (Time.time - lastDissolveSoundTime < DissolveSoundCooldown)
        {
            return;
        }

        lastDissolveSoundTime = Time.time;
        int index = Random.Range(0, DissolvePitches.Length);
        dissolveAudio.pitch = DissolvePitches[index];
        dissolveAudio.PlayOneShot(dissolveSound, dissolveVolume * SoundSettings.GetVolume(SoundChannel.Player));
    }

    void UpdateVisuals(float progressPercentage)
    {
        if (isFullyCharged)
        {
            return;
        }

        float target = progressPercentage * dissolveAtFullCharge;
        if (isReforming && target < currentDissolve)
        {
            return;
        }

        isReforming = false;
        currentDissolve = target;
        ApplyProperties(currentDissolve);
    }

    void ApplyProperties(float amount)
    {
        sr.GetPropertyBlock(propBlock);
        propBlock.SetFloat(DissolveAmountID, amount);
        propBlock.SetColor(DissolveColorID, edgeColor);
        sr.SetPropertyBlock(propBlock);
    }
}
