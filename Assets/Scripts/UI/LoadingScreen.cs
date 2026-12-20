using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour {
    private const float ActivationProgress = 0.9f;

    private static LoadingScreen instance;

    [SerializeField] private CanvasGroup group;
    [SerializeField] private float fadeDuration = 0.4f;
    [SerializeField] private float minimumShowTime = 0.8f;  // Set the minimum load time - prevent fast loads from only flashing the loading screen which would look weird
    [SerializeField] private GameObject loadingText;

    [Header("Story screen")]
    [SerializeField] private GameObject storyPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private GameObject pressKeyHint;
    [SerializeField] private string firstStageScene = "Stage_1";
    [SerializeField] private LoadingScreenContent firstStageContent = new LoadingScreenContent
    {
        title = "Prologue",
        body = "Darkness has crept into the forest around a small village. Trees wither, animals hide and the old paths are swallowed by shadow. One little wanderer decides not to wait until it reaches his home."
    };

    private bool isLoading;
    private AudioSource audioSource;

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
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public static bool IsLoading => instance != null && instance.isLoading;

    public static void Load(string sceneName, LoadingScreenContent content = null)
    {
        if (instance == null)
        {
            Debug.LogWarning("[LoadingScreen] No LoadingScreen in scene, loading anyway.");
            SceneManager.LoadScene(sceneName);
            return;
        }
        if (content == null && sceneName == instance.firstStageScene && SceneManager.GetActiveScene().name == Scenes.MENU_SCENE)
            content = instance.firstStageContent;
        instance.StartLoad(sceneName, content);
    }

    private void StartLoad(string sceneName, LoadingScreenContent content)
    {
        if (isLoading) return;  // Prevent multiple loads
        isLoading = true;
        StartCoroutine(LoadRoutine(sceneName, content));
    }

    private IEnumerator LoadRoutine(string sceneName, LoadingScreenContent content)
    {
        group.blocksRaycasts = true;
        storyPanel.SetActive(content != null);
        pressKeyHint.SetActive(false);
        loadingText.SetActive(true);
        if (content != null)
        {
            titleText.text = content.title;
            bodyText.text = content.body;
            if (content.sound != null)
                audioSource.PlayOneShot(content.sound, content.soundVolume * SoundSettings.GetVolume(SoundChannel.Music));
        }
        yield return Fade(1f);
        Time.timeScale = 0f;  // Freeze the scene so nothing can happen when loading

        float startTime = Time.unscaledTime;
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;

        while (op.progress < ActivationProgress || Time.unscaledTime - startTime < minimumShowTime)
        {
            yield return null;
        }

        if (content != null)
        {
            float shownAt = Time.unscaledTime;  // Additional time guard so that the player trying to walk doesn't accidentally skip the special loading screen
            while (Time.unscaledTime - shownAt < 1.5f) yield return null;
            loadingText.SetActive(false);
            pressKeyHint.SetActive(true);
            while (Keyboard.current != null && !Keyboard.current.anyKey.wasPressedThisFrame) yield return null;    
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
