using System;
using UnityEngine;

// Singleton that keeps the unlocked abilities of the player.

// Runs before other scripts, so the Instance exists when they need it.
[DefaultExecutionOrder(-100)]
public class PlayerAbilityManager : MonoBehaviour
{
    public static PlayerAbilityManager Instance { get; private set; }
    public event Action<AbilityType> OnAbilitiesUnlocked;
    [SerializeField] private AbilityType unlockedAbilities = AbilityType.None;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public bool IsUnlocked(AbilityType ability)
    {
        return (unlockedAbilities & ability) == ability;
    }
    public void Unlock(AbilityType abilitiesToUnlock)
    {
        // Keep only the abilities that are not unlocked yet, so the event is not sent for the old ones
        AbilityType newUnlocked = abilitiesToUnlock & ~unlockedAbilities;
        if (newUnlocked == AbilityType.None) return;
        unlockedAbilities |= newUnlocked;
        Debug.Log($"[PlayerAbilityManager] Unlocked: {newUnlocked}");
        OnAbilitiesUnlocked?.Invoke(newUnlocked);
    }
    public void SetUnlockedAbilities(AbilityType abilities)
    {
        unlockedAbilities = abilities;
    }
    public AbilityType GetUnlockedAbilities() => unlockedAbilities;
}
