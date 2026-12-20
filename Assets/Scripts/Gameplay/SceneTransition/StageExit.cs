using UnityEngine;

[System.Serializable]
public class LoadingScreenContent  // Optionally add specific content to the loading screen after defeating a boss
{
    public string title;
    [TextArea(3, 8)] public string body;
}

[RequireComponent(typeof(Collider2D))]
public class StageExit : MonoBehaviour
{
    [SerializeField] private BossBase boss;
    [SerializeField] private string nextSceneName;
    [SerializeField, Min(0)] private int nextSavePointId;  // ID of the save point at the start of the next stage
    [SerializeField] private LoadingScreenContent loadingScreenContent;

    private Collider2D exitTrigger;
    private bool was_used;

    private void Awake()
    {
        exitTrigger = GetComponent<Collider2D>();
        exitTrigger.isTrigger = true;
        exitTrigger.enabled = false;  // Doesn't work until the boss is defeated.
    }

    private void OnEnable()
    {
        if (boss != null) boss.OnBossDefeated += Open;        
    }

    private void OnDisable()
    {
        if (boss != null) boss.OnBossDefeated -= Open;
    }

    private void Open() => exitTrigger.enabled = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (was_used || other.isTrigger) return;
        if (other.GetComponent<PlayerMovement>() == null) return;

        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError($"[StageExit] Scene '{nextSceneName}' cannot be loaded.");
            return;
        }

        was_used = true;

        AbilityType abilities = PlayerAbilityManager.Instance != null ? PlayerAbilityManager.Instance.GetUnlockedAbilities() : AbilityType.None;

        if (!SaveSystem.TrySaveAtPoint(nextSceneName, nextSavePointId, abilities))
        {
            Debug.LogWarning("[StageExit] Nothing was saved (no active save profile or wrong save point id). Loading anyway.");
        }

        LoadingScreen.Load(nextSceneName, loadingScreenContent);
    }
}
