using UnityEngine;

[System.Serializable]
public class LoadingScreenContent  // Optionally add specific content to the loading screen after defeating a boss
{
    public string title;
    [TextArea(3, 8)] public string body;
    public AudioClip sound;
    [Range(0f, 1f)] public float soundVolume = 1f;
}

public class StageExit : MonoBehaviour
{
    [SerializeField] private Collider2D[] triggers;  // Every collider that triggers the stage exit
    [SerializeField] private BossBase boss;
    [SerializeField] private string nextSceneName;
    [SerializeField, Min(0)] private int nextSavePointId;  // ID of the save point at the start of the next stage
    [SerializeField] private LoadingScreenContent loadingScreenContent;
    [SerializeField] private bool saveProgress = true;  // only off for the final stage so the last save doesn't point to MainMenu

    private bool was_used;

    private void Awake()
    {
        if (triggers == null || triggers.Length == 0)
        {
            triggers = GetComponents<Collider2D>();  // Fallback to use the object's own collider (original StageExit objects all have one)
        }

        foreach (Collider2D t in triggers)
        {
            t.isTrigger = true;
            t.enabled = boss == null;  // Only enable after the stage's boss is defeated
        }
    }

    private void OnEnable()
    {
        if (boss != null) boss.OnBossDefeated += Open;        
    }

    private void OnDisable()
    {
        if (boss != null) boss.OnBossDefeated -= Open;
    }

    private void Open()
    {
        foreach (Collider2D t in triggers) t.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D other) => TryExit(other);

    public void TryExit(Collider2D other)
    {
        if (was_used || other.isTrigger) return;
        if (other.GetComponent<PlayerMovement>() == null) return;

        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError($"[StageExit] Scene '{nextSceneName}' cannot be loaded.");
            return;
        }

        was_used = true;

        if (saveProgress) {
            AbilityType abilities = PlayerAbilityManager.Instance != null ? PlayerAbilityManager.Instance.GetUnlockedAbilities() : AbilityType.None;

            if (!SaveSystem.TrySaveAtPoint(nextSceneName, nextSavePointId, abilities))
            {
                Debug.LogWarning("[StageExit] Nothing was saved (no active save profile or wrong save point id). Loading anyway.");
            }
        }

        LoadingScreen.Load(nextSceneName, loadingScreenContent);
    }
}
