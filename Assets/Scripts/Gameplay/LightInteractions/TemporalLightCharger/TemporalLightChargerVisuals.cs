using UnityEngine;

// Shows the charge progress with a color and a bloom animation.
[RequireComponent(typeof(SpriteRenderer), typeof(TemporalLightCharger))]
public class TemporalLightChargerVisuals : MonoBehaviour
{
    [SerializeField] private Color emptyColor = Color.gray;
    [SerializeField] private Color chargedColor = Color.yellow;
    [SerializeField] private string bloomStateName = "Bloom";

    private SpriteRenderer sr;
    private Animator animator;
    private TemporalLightCharger charger;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        charger = GetComponent<TemporalLightCharger>();
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            // The animation does not play on its own, its frame is set by the charge progress
            animator.speed = 0f;
        }
        sr.color = emptyColor;
    }

    private void OnEnable()
    {
        charger.OnChargeProgressAction += UpdateVisuals;
    }

    private void OnDisable()
    {
        charger.OnChargeProgressAction -= UpdateVisuals;
    }

    private void UpdateVisuals(float progressPercentage)
    {
        sr.color = Color.Lerp(emptyColor, chargedColor, progressPercentage);
        // A value of 1 would jump back to the first frame of a looping animation
        float normalizedTime = Mathf.Clamp(progressPercentage, 0f, 0.999f);
        if (animator != null)
        {
            animator.Play(bloomStateName, 0, normalizedTime);
        }
    }
}
