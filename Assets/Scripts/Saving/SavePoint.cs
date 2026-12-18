using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SavePoint : MonoBehaviour
{
    public static readonly List<SavePoint> All = new List<SavePoint>();

    [SerializeField, Min(0)] private int savePointId;
    [SerializeField] private Transform respawnPoint;       // where the player spawns 
    [SerializeField] private BoxCollider2D sectionBounds;  // camera bounds of the section this save point is in

    private bool was_used;

    public int SavePointId => savePointId;
    public Vector2 RespawnPosition => (respawnPoint != null ? respawnPoint : transform).position;
    public BoxCollider2D SectionBounds => sectionBounds;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] // AI suggestion
    private static void ResetStatics() => All.Clear();

    private void Awake() => All.Add(this);
    private void OnDestroy() => All.Remove(this);

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (was_used || other.isTrigger) return;
        if (other.GetComponent<PlayerMovement>() == null) return;

        was_used = true;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) health.SetRespawnPoint(RespawnPosition);

        AbilityType abilities = PlayerAbilityManager.Instance != null ? PlayerAbilityManager.Instance.GetUnlockedAbilities() : AbilityType.None;

        if (SaveSystem.TrySaveAtPoint(gameObject.scene.name, savePointId, abilities))
        {
            Debug.Log($"[SavePoint] Saved at point {savePointId}.");
        }
    }

    public void OnLoadedFrom()
    {
        was_used = true;
        // Enable section death zones (fixes a bug where the loaded section's death zones were not loaded)
        DeathZone.SetSectionEnabled(sectionBounds, true);
    }
}
