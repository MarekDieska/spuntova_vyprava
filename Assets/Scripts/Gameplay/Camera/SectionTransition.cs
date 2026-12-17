using System.Collections.Generic;
using UnityEngine;

public class SectionTransition : MonoBehaviour
{
    public static readonly List<SectionTransition> All = new List<SectionTransition>();
    [SerializeField] CameraController2D cameraController;
    [SerializeField] BoxCollider2D nextSectionBounds;
    [SerializeField] float duration = 0.7f;
    [SerializeField] Transform nextRoomRespawnPoint;
    [SerializeField] bool teleportToRespawn = false;

    [Header("Save Point")]
    [SerializeField] private bool isSavePoint = false;
    [SerializeField, Min(0)] private int savePointId;

    bool was_used = false;

    void Awake()
    {
        if (cameraController == null || nextSectionBounds != cameraController.LevelBounds)
        {
            SetNextDeathZonesEnabled(false);
        }
        All.Add(this);
    }

    public bool IsSavePoint => isSavePoint;
    public int SavePointId => savePointId;
    public Vector2 RespawnPosition => nextRoomRespawnPoint.position;
    public BoxCollider2D NextSectionBounds => nextSectionBounds;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // AI suggestion
    private static void ResetStatics() => All.Clear();

    private void OnDestroy() => All.Remove(this);

    void OnTriggerEnter2D(Collider2D other)
    {
        if (was_used == true || other.isTrigger == true)
        {
            return;
        }

        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player == null)
        {
            return;
        }

        was_used = true;
        SetNextDeathZonesEnabled(true);

        if (nextRoomRespawnPoint != null)
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.SetRespawnPoint(nextRoomRespawnPoint.position);
            }

            if (teleportToRespawn == true)
            {
                other.transform.position = nextRoomRespawnPoint.position;
                other.attachedRigidbody.linearVelocity = Vector2.zero;
            }
        }
        TrySave();
        cameraController.ChangeSection(nextSectionBounds, duration);
        gameObject.SetActive(false);
    }

    void SetNextDeathZonesEnabled(bool state)
    {
        if (nextSectionBounds == null || nextSectionBounds.transform.parent == null)
        {
            return;
        }

        DeathZone[] zones = nextSectionBounds.transform.parent.GetComponentsInChildren<DeathZone>(true);

        for (int i = 0; i < zones.Length; i++)
        {
            zones[i].enabled = state;
        }
    }

    private void TrySave()
    {
        if (!isSavePoint) return;

        AbilityType abilites = PlayerAbilityManager.Instance != null 
            ? PlayerAbilityManager.Instance.GetUnlockedAbilities()
            : AbilityType.None;

        if (SaveSystem.TrySaveAtPoint(gameObject.scene.name, savePointId, abilites))
        {
            Debug.Log($"[SectionTransition] Saved at point {savePointId}");
        }
    }
}
