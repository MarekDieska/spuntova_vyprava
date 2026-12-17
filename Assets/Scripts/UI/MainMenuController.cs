using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject profilePanel;
    [SerializeField] private DifficultyMenu difficultyPanel;

    [SerializeField] private Button startButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button difficultyBackButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        startButton.onClick.AddListener(ShowProfiles);
        backButton.onClick.AddListener(ShowMain);
        difficultyBackButton.onClick.AddListener(ShowProfiles);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void OnEnable() => ProfileSlotUI.NewGameRequested += ShowDifficulty;
    private void OnDisable() => ProfileSlotUI.NewGameRequested -= ShowDifficulty;

    private void Start() => ShowMain();

    private void Update()
    {
        // Bind back button to escape
        if (Keyboard.current != null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (difficultyPanel.gameObject.activeSelf) ShowProfiles();
        else if (profilePanel.activeSelf) ShowMain();
    }

    private void ShowMain() => ShowPanel(mainPanel);
    private void ShowProfiles() => ShowPanel(profilePanel);

    private void ShowDifficulty(int slot, string sceneName)
    {
        difficultyPanel.Open(slot, sceneName);
        ShowPanel(difficultyPanel.gameObject);
    }

    private void ShowPanel(GameObject panel)
    {
        mainPanel.SetActive(panel == mainPanel);
        profilePanel.SetActive(panel == profilePanel);
        difficultyPanel.gameObject.SetActive(panel == difficultyPanel.gameObject);
    }

    private void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
