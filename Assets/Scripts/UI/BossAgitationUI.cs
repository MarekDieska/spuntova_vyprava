using UnityEngine;
using UnityEngine.UI;

// Bar that shows how agitated the boss is during the fight.
public class BossAgitationUI : MonoBehaviour
{
    [Header("Encounter Reference")]
    [SerializeField] private BossEncounterTrigger encounterTrigger;
    [SerializeField] private BossBase trackedBoss;

    [Header("UI References")]
    [SerializeField] private GameObject barContainer;
    [SerializeField] private Image leftFillImage;
    [SerializeField] private Image rightFillImage;

    [Header("Bar Colors")]
    [SerializeField] private Color lowAgitationColor = Color.yellow;
    [SerializeField] private Color highAgitationColor = Color.orange;
    [SerializeField] private Color agitatedColor = Color.red;
    private void Awake()
    {
        // The bar has two halves that fill from the center to the sides
        ConfigureFillImage(leftFillImage, Image.OriginHorizontal.Right);
        ConfigureFillImage(rightFillImage, Image.OriginHorizontal.Left);

        SetFill(0f);

        if (barContainer != null)
            barContainer.SetActive(false);
    }

    private void OnEnable()
    {
        if (encounterTrigger != null)
        {
            encounterTrigger.OnEncounterStarted += HandleEncounterStarted;
            encounterTrigger.OnEncounterEnded += HandleEncounterEnded;
        }
        if (trackedBoss != null)
        {
            trackedBoss.OnAgitationChanged += HandleAgitationChanged;
        }
    }

    private void OnDisable()
    {
        if (encounterTrigger != null)
        {
            encounterTrigger.OnEncounterStarted -= HandleEncounterStarted;
            encounterTrigger.OnEncounterEnded -= HandleEncounterEnded;
        }
        if (trackedBoss != null)
        {
            trackedBoss.OnAgitationChanged -= HandleAgitationChanged;
        }
    }


    private void HandleEncounterStarted()
    {
        if (trackedBoss != null)
        {
            HandleAgitationChanged(trackedBoss.CurrentAgitation, trackedBoss.MaxAgitation, trackedBoss.IsAgitated);
        }

        barContainer.SetActive(true);
    }

    private void HandleEncounterEnded()
    {
        SetFill(0f);

        barContainer.SetActive(false);
    }

    private void HandleAgitationChanged(float current, float max, bool isAgitated)
    {
        float normalized = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        if (isAgitated) normalized = 1f;

        SetFill(normalized);

        if (!isAgitated)
        {
            SetBarColor(Color.Lerp(lowAgitationColor, highAgitationColor, normalized));
        }
        else
        {
            SetBarColor(agitatedColor);
        }
    }

    private void ConfigureFillImage(Image img, Image.OriginHorizontal origin)
    {
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Horizontal;
        img.fillOrigin = (int)origin;
    }

    private void SetFill(float normalized)
    {
        leftFillImage.fillAmount = normalized;
        rightFillImage.fillAmount = normalized;
    }

    private void SetBarColor(Color color)
    {
        leftFillImage.color = color;
        rightFillImage.color = color;
    }
}