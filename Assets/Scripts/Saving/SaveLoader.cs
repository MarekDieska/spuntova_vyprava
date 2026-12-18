using Unity.VisualScripting;
using UnityEngine;

public enum DeathRespawnMode { CurrentSection, LastSavePoint };

[DefaultExecutionOrder(100)]
public class SaveLoader : MonoBehaviour
{
    [SerializeField] private PlayerHealth player;
    [SerializeField] private CameraController2D cameraController;

    [Header("Respawn after death")]
    [SerializeField] private DeathRespawnMode deathRespawnMode = DeathRespawnMode.CurrentSection;

    private void Start()
    {
        if (player == null || cameraController == null)
        {
            Debug.LogError("[SaveLoader] Player or camera reference is missing.", this);
            return;
        }

        SaveData data = SaveSystem.Current;
        if (data == null) return;  // No active profile

        if (data.maxHp > 0)
        {
            player.SetMaxHealth(data.maxHp);
        }

        if (data.savePointId < 0) return;  // Start a new game

        SavePoint savePoint = FindSavePoint(data.savePointId);
        SectionTransition transition = savePoint == null ? FindTransition(data.savePointId) : null;
        if (savePoint == null && transition == null)
        {
            Debug.LogWarning($"[SaveLoader] No save point with ID {data.savePointId} in this scene.");
            return;
        }

        if (PlayerAbilityManager.Instance != null)
        {
            PlayerAbilityManager.Instance.SetUnlockedAbilities((AbilityType)data.unlockedAbilities); // Load unlocked abilities
        }

        Vector2 position = savePoint != null ? savePoint.RespawnPosition : transition.RespawnPosition;
        BoxCollider2D bounds = savePoint != null ? savePoint.SectionBounds : transition.NextSectionBounds;

        player.SetRespawnPoint(position);
        player.transform.position = position;
        Physics2D.SyncTransforms();

        cameraController.ChangeSection(bounds, 0f);
        cameraController.Snap();

        if (savePoint != null) savePoint.OnLoadedFrom();
        else transition.OnLoadedFrom();
    }

    public bool RespawnAtSavePoint
    {
        get
        {
            // Only check saving mode if playing in the editor
            #if UNITY_EDITOR
                if (deathRespawnMode != DeathRespawnMode.LastSavePoint) return false;
            #endif
            return SaveSystem.Current != null;  // without an active profile there is no save to load
        }
    }

    public void ReloadFromSave() => LoadingScreen.Load(gameObject.scene.name);

    private static SavePoint FindSavePoint(int id)
    {
        // Loop through the save points and return the one where its ID matches the saved ID
        foreach (SavePoint p in SavePoint.All)
        {
            if (p.SavePointId == id) return p;
        }
        return null;
    }

    private static SectionTransition FindTransition(int id)
    {
        foreach (SectionTransition t in SectionTransition.All)
        {
            if (t.IsSavePoint && t.SavePointId == id)
            {
                return t;
            }
        }
        return null;
    }
}
