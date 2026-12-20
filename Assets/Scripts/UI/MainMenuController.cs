using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject profilePanel;
    [SerializeField] private DifficultyMenu difficultyPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject audioPanel;

    [SerializeField] private Button startButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button difficultyBackButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button settingsAudioButton;
    [SerializeField] private Button settingsBackButton;
    [SerializeField] private Button audioBackButton;

    private void Awake()
    {
        startButton.onClick.AddListener(ShowProfiles);
        backButton.onClick.AddListener(ShowMain);
        difficultyBackButton.onClick.AddListener(ShowProfiles);
        quitButton.onClick.AddListener(QuitGame);
        optionsButton.onClick.AddListener(ShowSettings);
        settingsAudioButton.onClick.AddListener(ShowAudio);
        settingsBackButton.onClick.AddListener(ShowMain);
        audioBackButton.onClick.AddListener(BackFromAudio);
    }

    private void OnEnable() => ProfileSlotUI.NewGameRequested += ShowDifficulty;
    private void OnDisable() => ProfileSlotUI.NewGameRequested -= ShowDifficulty;

    private void Start() => ShowMain();

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (audioPanel.activeSelf) BackFromAudio();
        else if (settingsPanel.activeSelf) ShowMain();
        else if (difficultyPanel.gameObject.activeSelf) ShowProfiles();
        else if (profilePanel.activeSelf) ShowMain();
    }

    private void ShowMain() => ShowPanel(mainPanel);
    private void ShowProfiles() => ShowPanel(profilePanel);
    private void ShowSettings() => ShowPanel(settingsPanel);
    private void ShowAudio() => ShowPanel(audioPanel);

    private void BackFromAudio()
    {
        SoundSettings.Save();
        ShowSettings();
    }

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
        settingsPanel.SetActive(panel == settingsPanel);
        audioPanel.SetActive(panel == audioPanel);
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
