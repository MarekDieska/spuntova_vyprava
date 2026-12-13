using System.Collections;
using UnityEngine;

// Root that shows a warning, erupts from the ground and retracts.
[RequireComponent(typeof(Collider2D))]
public class CorruptedRoot : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float eruptTime = 0.12f;
    [SerializeField] private float retractTime = 0.25f;
    [SerializeField] private Transform rootVisual;
    [SerializeField] private GameObject warningVisual;

    private Collider2D rootCollider;
    private Vector3 fullScale = Vector3.one;

    private void Awake()
    {
        rootCollider = GetComponent<Collider2D>();
        rootCollider.isTrigger = true;
        rootCollider.enabled = false;

        if (rootVisual != null)
        {
            fullScale = rootVisual.localScale;
            SetGrowth(0f);
        }
        if (warningVisual != null)
            warningVisual.SetActive(false);
    }

    public void Initialize(float warningTime, float activeTime)
    {
        StartCoroutine(LifeRoutine(warningTime, activeTime));
    }

    private IEnumerator LifeRoutine(float warningTime, float activeTime)
    {
        if (warningVisual != null) warningVisual.SetActive(true);
        yield return new WaitForSeconds(warningTime);
        if (warningVisual != null) warningVisual.SetActive(false);

        rootCollider.enabled = true;
        yield return GrowRoutine(0f, 1f, eruptTime);
        yield return new WaitForSeconds(activeTime);

        rootCollider.enabled = false;
        yield return GrowRoutine(1f, 0f, retractTime);
        Destroy(gameObject);
    }

    private IEnumerator GrowRoutine(float from, float to, float duration)
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            SetGrowth(Mathf.Lerp(from, to, t / duration));
            yield return null;
        }
        SetGrowth(to);
    }

    private void SetGrowth(float growth)
    {
        if (rootVisual == null) return;
        // The pivot is on the ground, so scaling only the height makes the root grow upwards
        rootVisual.localScale = new Vector3(fullScale.x, fullScale.y * growth, fullScale.z);
    }

    private void OnTriggerEnter2D(Collider2D other) => TryDamagePlayer(other);

    private void OnTriggerStay2D(Collider2D other) => TryDamagePlayer(other);

    private void TryDamagePlayer(Collider2D other)
    {
        if (other.CompareTag(Tags.PLAYER) && other.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(damage);
        }
    }
}
