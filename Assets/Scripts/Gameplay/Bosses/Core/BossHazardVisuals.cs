using System.Collections;
using UnityEngine;

// Dissolve shader effects of a hazard: glow while charging, flash when ready, dissolve after use and reform.
[RequireComponent(typeof(SpriteRenderer), typeof(BossHazard), typeof(TemporalLightCharger))]
public class BossHazardVisuals : MonoBehaviour
{
    [Header("Dissolve & Reform Timing")]
    [SerializeField] private float dissolveSpeed = 1.25f;
    [SerializeField] private float reformSpeed = 1.25f;

    [Header("Charge & Active Visuals")]
    [SerializeField] private float chargedDissolveShimmer = 0.2f;
    [ColorUsage(true, true)]
    [SerializeField] private Color inactiveEdgeColor = Color.black;
    [ColorUsage(true, true)]
    [SerializeField] private Color activeEdgeColor = new Color(2.5f, 1.8f, 0.4f, 1f);

    [Header("Optional Impact Burst")]
    [SerializeField] private ParticleSystem impactBurstParticles;

    private static readonly int DissolveAmountID = Shader.PropertyToID("_DissolveAmount");
    private static readonly int DissolveColorID = Shader.PropertyToID("_DissolveColor");

    private SpriteRenderer spriteRenderer;
    private BossHazard hazard;
    private TemporalLightCharger charger;
    private MaterialPropertyBlock propBlock;

    private Coroutine transitionRoutine;
    private bool isDissolvedState = false;
    private float currentDissolve = 0f;
    private Color currentEdgeColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        hazard = GetComponent<BossHazard>();
        charger = GetComponent<TemporalLightCharger>();
        // Property block changes the shader values per object without creating a new material instance
        propBlock = new MaterialPropertyBlock();

        currentEdgeColor = inactiveEdgeColor;
        ApplyProperties(0f, currentEdgeColor);

        AudioSource readyAudio = gameObject.AddComponent<AudioSource>();
        readyAudio.playOnAwake = false;
        readyAudio.clip = Resources.Load<AudioClip>("Audio/ThornReady");
    }

    private void OnEnable()
    {
        charger.OnChargeStateChangedAction += HandleCharged;
        hazard.OnHazardExpended += HandleHazardExpended;
        hazard.OnHazardReformed += HandleHazardReformed;
        charger.OnChargeProgressAction += HandleChargeProgress;
    }

    private void OnDisable()
    {
        charger.OnChargeStateChangedAction -= HandleCharged;
        hazard.OnHazardExpended -= HandleHazardExpended;
        hazard.OnHazardReformed -= HandleHazardReformed;
        charger.OnChargeProgressAction -= HandleChargeProgress;
    }

    private void HandleChargeProgress(float progress)
    {
        if (isDissolvedState) return;

        // Only a slight dissolve while charging, the full one is played when the hazard is used
        currentDissolve = progress * chargedDissolveShimmer;
        currentEdgeColor = Color.Lerp(inactiveEdgeColor, activeEdgeColor, progress);
        ApplyProperties(currentDissolve, currentEdgeColor);
    }

    void HandleCharged(bool charged)
    {
        if (charged == false || isDissolvedState == true)
        {
            return;
        }

        AudioSource readyAudio = GetComponent<AudioSource>();
        readyAudio.PlayOneShot(readyAudio.clip, SoundSettings.GetVolume(SoundChannel.Player));

        if (transitionRoutine != null)
        {
            StopCoroutine(transitionRoutine);
        }

        transitionRoutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        float t = 0f;

        while (t < 1f)
        {
            ApplyProperties(currentDissolve, activeEdgeColor * Mathf.Lerp(4f, 1f, t));
            yield return null;
            t = t + Time.deltaTime;
        }

        transitionRoutine = null;
    }

    public void HandleHazardExpended()
    {
        if (transitionRoutine != null) StopCoroutine(transitionRoutine);
        transitionRoutine = StartCoroutine(DissolveRoutine());
    }

    public void HandleHazardReformed()
    {
        if (transitionRoutine != null) StopCoroutine(transitionRoutine);
        transitionRoutine = StartCoroutine(ReformRoutine());
    }

    private IEnumerator DissolveRoutine()
    {
        isDissolvedState = true;

        if (impactBurstParticles != null)
        {
            impactBurstParticles.transform.position = transform.position;
            impactBurstParticles.Play();
        }

        while (currentDissolve < 1f)
        {
            currentDissolve = Mathf.MoveTowards(currentDissolve, 1f, dissolveSpeed * Time.deltaTime);
            ApplyProperties(currentDissolve, activeEdgeColor);
            yield return null;
        }

        transitionRoutine = null;
    }

    private IEnumerator ReformRoutine()
    {
        isDissolvedState = true;

        while (currentDissolve > 0f)
        {
            currentDissolve = Mathf.MoveTowards(currentDissolve, 0f, reformSpeed * Time.deltaTime);
            Color color = Color.Lerp(inactiveEdgeColor, activeEdgeColor, currentDissolve);
            ApplyProperties(currentDissolve, color);
            yield return null;
        }

        currentEdgeColor = inactiveEdgeColor;
        ApplyProperties(0f, currentEdgeColor);
        isDissolvedState = false;
        transitionRoutine = null;
    }

    private void ApplyProperties(float amount, Color color)
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (propBlock == null) propBlock = new MaterialPropertyBlock();

        spriteRenderer.GetPropertyBlock(propBlock);
        propBlock.SetFloat(DissolveAmountID, amount);
        propBlock.SetColor(DissolveColorID, color);
        spriteRenderer.SetPropertyBlock(propBlock);
    }
}