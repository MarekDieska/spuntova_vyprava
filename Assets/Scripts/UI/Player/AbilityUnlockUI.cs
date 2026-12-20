using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Popup with the description of newly unlocked abilities. The player cannot move until it is closed.
public class AbilityUnlockUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject unlockPanel;
    [SerializeField] private TMP_Text abilityDescriptionText;
    [SerializeField] private Button continueButton;

    [Header("Player References")]
    [SerializeField] private PlayerMovement playerMovement;

    private bool isSubscribed = false;

    private void Awake()
    {
        if (unlockPanel != null)
            unlockPanel.SetActive(false);

        if (continueButton != null)
            continueButton.onClick.AddListener(ClosePopup);
    }

    private void Start()
    {
        TrySubscribe();
    }

    private void OnEnable()
    {
        TrySubscribe();
    }

    private void OnDisable()
    {
        if (isSubscribed && PlayerAbilityManager.Instance != null)
        {
            PlayerAbilityManager.Instance.OnAbilitiesUnlocked -= ShowUnlockPopup;
            isSubscribed = false;
        }
    }

    // Called from both OnEnable and Start, because the ability manager may not exist yet in OnEnable
    private void TrySubscribe()
    {
        if (isSubscribed || PlayerAbilityManager.Instance == null) return;

        PlayerAbilityManager.Instance.OnAbilitiesUnlocked += ShowUnlockPopup;
        isSubscribed = true;
    }

    private void ShowUnlockPopup(AbilityType unlockedAbilities)
    {
        if (unlockedAbilities == AbilityType.None) return;

        BuildDisplayText(unlockedAbilities, out string description);


        if (abilityDescriptionText != null)
            abilityDescriptionText.text = description;

        if (playerMovement != null)
        {
            playerMovement.SetControlEnabled(false);
        }

        if (unlockPanel != null)
            unlockPanel.SetActive(true);

        if (continueButton != null)
            EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }

    private void ClosePopup()
    {
        if (unlockPanel != null)
            unlockPanel.SetActive(false);

        if (playerMovement != null)
        {
            playerMovement.SetControlEnabled(true);
        }
    }


    private void BuildDisplayText(AbilityType abilities, out string description)
    {
        List<string> names = new List<string>();
        List<string> descriptions = new List<string>();

        if ((abilities & AbilityType.DoubleJump) == AbilityType.DoubleJump)
        {
            names.Add(AbilitiesNames.DOUBLE_JUMP);
            descriptions.Add("• <b>Double Jump:</b> Press Jump again while mid-air to reach higher ledges.");
        }

        if ((abilities & AbilityType.Dash) == AbilityType.Dash)
        {
            names.Add(AbilitiesNames.DASH);
            descriptions.Add("• <b>Dash:</b> Press [SHIFT] to burst horizontally across gaps or away from walls.");
        }

        if ((abilities & AbilityType.GrapplingHook) == AbilityType.GrapplingHook)
        {
            names.Add(AbilitiesNames.GRAPPLING_HOOK);
            descriptions.Add("• <b>Grappling Hook:</b> Latch onto anchor points using [RBUTTON] to swing across chasms.");
        }

        if ((abilities & AbilityType.Glide) == AbilityType.Glide)
        {
            names.Add(AbilitiesNames.GLIDE);
            descriptions.Add("• <b>Glide:</b> Press [SPACE] in mid-air to fly toward the cursor. Press [SPACE], [JUMP] or [DOWN] to stop.");
        }

        description = string.Join("\n", descriptions);
    }
}