using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour {
    private const float ActivationProgress = 0.9f;

    private static LoadingScreen instance;

    [SerializeField] private CanvasGroup group;
    [SerializeField] private float fadeDuration = 0.4f;
    [SerializeField] private float minimumShowTime = 0.8f;  // Set the minimum load time - prevent fast loads from only flashing the loading screen which would look weird

    private bool isLoading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // AI suggestion
    private static void ResetStatics() => instance = null;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);  // Get rid of copies
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);  // Use the same LoadingScreen instance throughout every load
    }

    public static bool IsLoading => instance != null && instance.isLoading;

    public static void Load(string sceneName)
    {
        if (instance == null)
        {
            Debug.LogWarning("[LoadingScreen] No LoadingScreen in scene, loading anyway.");
            SceneManager.LoadScene(sceneName);
            return;
        }
        instance.StartLoad(sceneName);
    }

    private void StartLoad(string sceneName)
    {
        if (isLoading) return;  // Prevent multiple loads
        isLoading = true;
        StartCoroutine(LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        group.blocksRaycasts = true;
        yield return Fade(1f);
        Time.timeScale = 0f;  // Freeze the scene so nothing can happen when loading

        float startTime = Time.unscaledTime;
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;

        while (op.progress < ActivationProgress || Time.unscaledTime - startTime < minimumShowTime)
        {
            yield return null;
        }

        Time.timeScale = 1f;  // Set time scale back to normal
        op.allowSceneActivation = true;
        while (!op.isDone) yield return null;
        yield return null;  // One extra call to give time to run SaveLoader.Start <- AI suggestion

        yield return Fade(0f);
        group.blocksRaycasts = false;
        isLoading = false;
    }

    private IEnumerator Fade(float target)
    {
        float from = group.alpha;
        for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(from, target, t / fadeDuration);
            yield return null;
        }
        group.alpha = target;
    }
}
