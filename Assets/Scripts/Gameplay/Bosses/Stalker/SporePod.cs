using System.Collections;
using UnityEngine;

// Pod on the ground that swells and explodes shortly after the player pulls it.
public class SporePod : StalkerHazard
{
    [Header("Pod Settings")]
    [SerializeField] private float fuseTime = 0.35f;
    [SerializeField] private float fuseScale = 1.35f;

    protected override void OnTriggered()
    {
        StartCoroutine(FuseRoutine());
    }

    private IEnumerator FuseRoutine()
    {
        Vector3 startScale = transform.localScale;
        for (float t = 0f; t < fuseTime; t += Time.deltaTime)
        {
            transform.localScale = startScale * Mathf.Lerp(1f, fuseScale, t / fuseTime);
            yield return null;
        }

        Explode();
    }
}
