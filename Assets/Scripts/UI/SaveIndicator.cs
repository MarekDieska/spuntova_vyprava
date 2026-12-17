using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class SaveIndicator : MonoBehaviour
{
    [SerializeField] private float fadeInTime = 0.2f;
    [SerializeField] private float holdTime = 1.2f;
    [SerializeField] private float fadeOutTime = 0.6f;

    private CanvasGroup group;
    private Coroutine running;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;
    }

    private void OnEnable() => SaveSystem.Saved += Show;
    private void OnDisable() => SaveSystem.Saved -= Show;

    private void Show()
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        yield return Fade(group.alpha, 1f, fadeInTime);     // Fade in
        yield return new WaitForSecondsRealtime(holdTime);  // Wait
        yield return Fade(1f, 0f, fadeOutTime);             // Fade out
        running = null;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        group.alpha = to;
    }
}
