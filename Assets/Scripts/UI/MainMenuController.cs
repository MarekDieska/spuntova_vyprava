using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject profilePanel;
    [SerializeField] private DifficultyMenu difficultyPanel;
    [SerializeField] private GameObject settingsPanel;

    [SerializeField] private Button startButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button difficultyBackButton;
    [SerializeField] private Button settingsBackButton;

    [SerializeField] private Button firstProfileButton;
    [SerializeField] private Button difficultyConfirmButton;
    [SerializeField] private Button firstSettingsTab;

    private void Awake()
    {
        startButton.onClick.AddListener(ShowProfiles);
        optionsButton.onClick.AddListener(ShowSettings);
        quitButton.onClick.AddListener(QuitGame);
        backButton.onClick.AddListener(ShowMain);
        difficultyBackButton.onClick.AddListener(ShowProfiles);
        settingsBackButton.onClick.AddListener(BackFromSettings);
    }

    private void OnEnable() => ProfileSlotUI.NewGameRequested += ShowDifficulty;
    private void OnDisable() => ProfileSlotUI.NewGameRequested -= ShowDifficulty;

    private void Start() => ShowMain();

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (settingsPanel.activeSelf) BackFromSettings();
        else if (difficultyPanel.gameObject.activeSelf) ShowProfiles();
        else if (profilePanel.activeSelf) ShowMain();
    }

    private void ShowMain() => ShowPanel(mainPanel, startButton);
    private void ShowProfiles() => ShowPanel(profilePanel, firstProfileButton);
    private void ShowSettings() => ShowPanel(settingsPanel, firstSettingsTab);

    private void BackFromSettings()
    {
        SoundSettings.Save();
        ShowMain();
    }

    private void ShowDifficulty(int slot, string sceneName)
    {
        difficultyPanel.Open(slot, sceneName);
        ShowPanel(difficultyPanel.gameObject, difficultyConfirmButton);
    }

    private void ShowPanel(GameObject panel, Button selected)
    {
        mainPanel.SetActive(panel == mainPanel);
        profilePanel.SetActive(panel == profilePanel);
        difficultyPanel.gameObject.SetActive(panel == difficultyPanel.gameObject);
        settingsPanel.SetActive(panel == settingsPanel);
        EventSystem.current.SetSelectedGameObject(selected.gameObject);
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
