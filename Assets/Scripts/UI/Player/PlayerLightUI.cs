using UnityEngine;
using UnityEngine.UI;

// Bar with the remaining light energy, changes color on low energy and overheating.
public class PlayerLightUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject player;
    [SerializeField] private BaseLightAbility[] lightAbilities;
    [SerializeField] private Image fillImage;

    [Header("Bar Colors")]
    [SerializeField] private Color normalColor = Color.cyan;
    [SerializeField] private Color lowEnergyColor = Color.yellow;
    [SerializeField] private Color overheatedColor = Color.red;

    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindWithTag(Tags.PLAYER);
        }
        if ((lightAbilities == null || lightAbilities.Length == 0) && player != null)
        {
            lightAbilities = player.GetComponents<BaseLightAbility>();
        }
    }
    private void OnEnable()
    {
        fillImage.transform.parent.gameObject.SetActive(true);
        for (int i = 0; i < lightAbilities.Length; i++)
        {
            BaseLightAbility ability = lightAbilities[i];
            if (ability == null) continue;

            ability.OnEnergyChangedAction += HandleEnergyChanged;

            if (ability.isActiveAndEnabled)
            {
                UpdateBar(ability.GetEnergyPercentage(), ability.IsOverheated(), ability.GetLowEnergyThreshold());
            }
        }
    }
    private void OnDisable()
    {
        for (int i = 0; i < lightAbilities.Length; i++)
        {
            if (lightAbilities[i] != null)
            {
                lightAbilities[i].OnEnergyChangedAction -= HandleEnergyChanged;
            }
        }
    }
    private void HandleEnergyChanged(float currentEnergy, float maxEnergy, float lowEnergyThreshold, bool isOverheated)
    {
        float normalized = maxEnergy > 0f ? Mathf.Clamp01(currentEnergy / maxEnergy) : 0f;
        UpdateBar(normalized, isOverheated, lowEnergyThreshold);
    }

    private void UpdateBar(float normalized, bool isOverheated, float lowEnergyThreshold)
    {
        fillImage.fillAmount = normalized;

        if (isOverheated)
        {
            fillImage.color = overheatedColor;
        }
        else if (normalized <= lowEnergyThreshold)
        {
            fillImage.color = lowEnergyColor;
        }
        else
        {
            fillImage.color = normalColor;
        }
    }

}
