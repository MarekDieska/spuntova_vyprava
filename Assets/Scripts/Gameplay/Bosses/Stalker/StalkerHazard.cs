using System.Collections;
using UnityEngine;

// Shared base of nests and pods: reacts to the grapple pull, explodes, damages the boss in the radius and releases a fly swarm.
[RequireComponent(typeof(Collider2D), typeof(GrapplePoint))]
public abstract class StalkerHazard : MonoBehaviour
{
    [Header("Hazard Settings")]
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private float surfaceOffset = 0.5f;
    [SerializeField] private ParticleSystem breakParticlesPrefab;

    [Header("Explosion")]
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float blastDuration = 0.3f;
    [SerializeField] private Color blastColor = new Color(0.55f, 0.9f, 0.3f, 0.6f);

    public bool IsTriggered { get; private set; }
    public float SurfaceOffset => surfaceOffset;

    protected StalkerBoss Stalker { get; private set; }
    protected bool HasExploded { get; private set; }

    private GrapplePoint grapplePoint;

    protected virtual void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        grapplePoint = GetComponent<GrapplePoint>();

        if (grapplePoint.Type != GrapplePoint.GrappleType.Pull)
            Debug.LogWarning($"[{name}] Grapple Point type has to be Pull, otherwise the player swings on it.", this);
    }

    private void OnEnable()
    {
        grapplePoint.OnPulled += HandlePulled;
    }

    private void OnDisable()
    {
        grapplePoint.OnPulled -= HandlePulled;
    }

    public void Initialize(StalkerBoss stalker)
    {
        Stalker = stalker;
    }

    private void HandlePulled()
    {
        if (IsTriggered) return;
        IsTriggered = true;

        grapplePoint.enabled = false;
        OnTriggered();
    }

    protected abstract void OnTriggered();

    protected void Explode()
    {
        if (HasExploded) return;
        HasExploded = true;

        DamageBossInRadius();
        StartCoroutine(BlastRoutine());
    }

    private void DamageBossInRadius()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        for (int i = 0; i < hits.Length; i++)
        {
            // Only the body of the boss counts, not his attack hitboxes
            if (hits[i].isTrigger) continue;

            BossBase boss = hits[i].GetComponentInParent<BossBase>();
            if (boss != null)
            {
                boss.TakeDamage(damageAmount);
                break;
            }
        }
    }

    private IEnumerator BlastRoutine()
    {
        SpriteRenderer hazardRenderer = GetComponent<SpriteRenderer>();
        hazardRenderer.enabled = false;

        GameObject blast = new GameObject("Blast");
        blast.transform.SetParent(transform, false);

        SpriteRenderer blastRenderer = blast.AddComponent<SpriteRenderer>();
        blastRenderer.sprite = hazardRenderer.sprite;
        blastRenderer.sharedMaterial = hazardRenderer.sharedMaterial;
        blastRenderer.sortingLayerID = hazardRenderer.sortingLayerID;
        blastRenderer.sortingOrder = hazardRenderer.sortingOrder + 1;

        // The blast is a child of the hazard, so the scale is calculated to match the real explosion radius
        float spriteSize = hazardRenderer.sprite.bounds.size.x * transform.lossyScale.x;
        float fullScale = explosionRadius * 2f / spriteSize;

        for (float t = 0f; t < blastDuration; t += Time.deltaTime)
        {
            float progress = t / blastDuration;
            blast.transform.localScale = Vector3.one * (fullScale * Mathf.Clamp01(progress * 2f));
            Color color = blastColor;
            color.a *= 1f - progress;
            blastRenderer.color = color;
            yield return null;
        }

        Break();
    }

    private void Break()
    {
        if (breakParticlesPrefab != null)
        {
            ParticleSystem particles = Instantiate(breakParticlesPrefab, transform.position, Quaternion.identity);
            particles.Play();
            Destroy(particles.gameObject, 3f);
        }

        if (Stalker != null)
            Stalker.SpawnSwarm(transform.position);

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
