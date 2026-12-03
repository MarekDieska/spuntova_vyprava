using System.Collections.Generic;
using UnityEngine;

public class SectionTransition : MonoBehaviour
{
    public static readonly List<SectionTransition> All = new List<SectionTransition>();

    [SerializeField] private CameraController2D cameraController;
    [SerializeField] private BoxCollider2D nextSectionBounds;
    [SerializeField] private float duration = 0.7f;
    [SerializeField] private Transform nextRoomRespawnPoint;
    [SerializeField] private bool teleportToRespawn = false;
    private bool used;

    void Awake()
    {
        if (cameraController == null || nextSectionBounds != cameraController.LevelBounds)
        {
            SetNextDeathZonesEnabled(false);
        }
        All.Add(this); 
    }

    [Header("Save Point")]
    [SerializeField] private bool isSavePoint = false;
    [SerializeField, Min(0)] private int savePointId;
    public bool IsSavePoint => isSavePoint;
    public int SavePointId => savePointId;
    public Vector2 RespawnPosition => nextRoomRespawnPoint.position;
    public BoxCollider2D NextSectionBounds => nextSectionBounds;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => All.Clear();
    private void OnDestroy() => All.Remove(this);

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!used && !other.isTrigger && other.TryGetComponent<PlayerMovement>(out _))
        {
            used = true;
            SetNextDeathZonesEnabled(true);
            if (nextRoomRespawnPoint != null && other.TryGetComponent<PlayerHealth>(out PlayerHealth playerHealth))
            {
                playerHealth.SetRespawnPoint(nextRoomRespawnPoint.position);
            }
            if (teleportToRespawn && nextRoomRespawnPoint != null)
            {
                other.transform.position = nextRoomRespawnPoint.position;
                other.attachedRigidbody.linearVelocity = Vector2.zero;
            }
            TrySave();
            cameraController.ChangeSection(nextSectionBounds, duration);
            gameObject.SetActive(false);
        }
    }

    void SetNextDeathZonesEnabled(bool state)
    {
        if (nextSectionBounds == null || nextSectionBounds.transform.parent == null)
        {
            return;
        }

        foreach (DeathZone zone in nextSectionBounds.transform.parent.GetComponentsInChildren<DeathZone>(true))
        {
            zone.enabled = state;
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
