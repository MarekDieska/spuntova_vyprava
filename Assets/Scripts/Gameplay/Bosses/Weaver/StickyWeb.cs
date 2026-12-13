using System.Collections;
using UnityEngine;

// Web that slows the player down. It can be burned away with light.
[RequireComponent(typeof(Collider2D), typeof(TemporalLightCharger))]
public class StickyWeb : MonoBehaviour
{
    [Header("Slow Settings")]
    [Range(0.1f, 1f)]
    [SerializeField] private float slowMultiplier = 0.45f;
    [SerializeField] private float exitSlowDuration = 0.45f;

    [Header("Dissolve Cleanup")]
    [SerializeField] private float destroyDelay = 0.15f;

    private Collider2D webCollider;
    private TemporalLightCharger lightCharger;
    private PlayerMovement slowedPlayer;
    private Coroutine slowRoutine;
    private bool isDissolved = false;

    private void Awake()
    {
        webCollider = GetComponent<Collider2D>();
        webCollider.isTrigger = true;
        lightCharger = GetComponent<TemporalLightCharger>();
    }

    private void OnEnable()
    {
        lightCharger.OnChargeStateChangedAction += HandleChargeStateChanged;
    }

    private void OnDisable()
    {
        lightCharger.OnChargeStateChangedAction -= HandleChargeStateChanged;
        // Without this the player would stay slowed after the web is destroyed
        ClearSlow();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag(Tags.PLAYER))
            ApplySlow(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag(Tags.PLAYER))
            ApplySlow(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag(Tags.PLAYER)) return;
        if (slowedPlayer == null) return;

        PlayerMovement exitingPlayer = other.GetComponent<PlayerMovement>();
        if (exitingPlayer == slowedPlayer)
        {
            if (slowRoutine != null) StopCoroutine(slowRoutine);

            // The slow lasts a bit longer after leaving the web
            if (exitSlowDuration > 0f && isActiveAndEnabled)
            {
                slowRoutine = StartCoroutine(SlowRoutine());
            }
            else
            {
                ClearSlow();
            }
        }
    }

    private void ApplySlow(Collider2D other)
    {
        if (isDissolved) return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player == null) return;

        if (slowRoutine != null)
        {
            StopCoroutine(slowRoutine);
            slowRoutine = null;
        }

        if (slowedPlayer == null)
        {
            slowedPlayer = player;
            slowedPlayer.SetSpeedModifier(this, slowMultiplier);
        }
    }

    private IEnumerator SlowRoutine()
    {
        yield return new WaitForSeconds(exitSlowDuration);
        slowRoutine = null;
        ClearSlow();
    }

    private void ClearSlow()
    {
        if (slowRoutine != null)
        {
            StopCoroutine(slowRoutine);
            slowRoutine = null;
        }

        if (slowedPlayer != null)
        {
            slowedPlayer.RemoveSpeedModifier(this);
            slowedPlayer = null;
        }
    }

    private void HandleChargeStateChanged(bool isCharged)
    {
        if (!isCharged || isDissolved) return;

        isDissolved = true;
        webCollider.enabled = false;
        lightCharger.enabled = false;
        ClearSlow();

        StartCoroutine(DestroyAfterDissolveRoutine());
    }

    private IEnumerator DestroyAfterDissolveRoutine()
    {
        if (destroyDelay > 0f)
            yield return new WaitForSeconds(destroyDelay);

        Destroy(gameObject);
    }
}