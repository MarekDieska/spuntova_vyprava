using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject mainPanel;
    [SerializeField] GameObject settingsPanel;
    [SerializeField] GameObject background;
    [SerializeField] DeathUI deathUI;
    [SerializeField] GameObject resumeButton;
    [SerializeField] GameObject firstSettingsTab;

    bool paused = false;

    void Start()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(false);
        background.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (deathUI != null && deathUI.IsOpen) return;  // Don't open the pause menu if the death panel is open
        if (LoadingScreen.IsLoading) return;            // Don't open the pause menu while loading

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (paused == false)
            {
                Pause();
            }
            else if (settingsPanel.activeSelf)
            {
                Back();
            }
            else
            {
                Resume();
            }
        }
    }

    public void Pause()
    {
        paused = true;
        Time.timeScale = 0;

        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
        background.SetActive(true);
        EventSystem.current.SetSelectedGameObject(resumeButton);
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1;

        mainPanel.SetActive(false);
        settingsPanel.SetActive(false);
        background.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(firstSettingsTab);
    }

    public void Back()
    {
        SoundSettings.Save();

        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(resumeButton);
    }

    public void BackToMenu()
    {
        Resume();
        LoadingScreen.Load(Scenes.MENU_SCENE);
    }
}
