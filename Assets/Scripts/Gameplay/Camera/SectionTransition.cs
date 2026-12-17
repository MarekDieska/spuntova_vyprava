using UnityEngine;

public class SectionTransition : MonoBehaviour
{
    [SerializeField] CameraController2D cameraController;
    [SerializeField] BoxCollider2D nextSectionBounds;
    [SerializeField] float duration = 0.7f;
    [SerializeField] Transform nextRoomRespawnPoint;
    [SerializeField] bool teleportToRespawn = false;

    bool was_used = false;

    void Awake()
    {
        if (cameraController == null || nextSectionBounds != cameraController.LevelBounds)
        {
            SetNextDeathZonesEnabled(false);
        }
    }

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
}
