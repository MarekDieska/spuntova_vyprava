using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject mainPanel;
    [SerializeField] GameObject settingsPanel;
    [SerializeField] GameObject audioPanel;
    [SerializeField] GameObject background;
    [SerializeField] DeathUI deathUI;

    bool paused = false;

    void Start()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(false);
        audioPanel.SetActive(false);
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
            else if (audioPanel.activeSelf)
            {
                BackToSettings();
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
        audioPanel.SetActive(false);
        background.SetActive(true);
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1;

        mainPanel.SetActive(false);
        settingsPanel.SetActive(false);
        audioPanel.SetActive(false);
        background.SetActive(false);
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
        audioPanel.SetActive(false);
    }

    public void Back()
    {
        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
        audioPanel.SetActive(false);
    }

    public void OpenAudio()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(false);
        audioPanel.SetActive(true);
    }

    public void BackToSettings()
    {
        SoundSettings.Save();

        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
        audioPanel.SetActive(false);
    }

    public void BackToMenu()
    {
        Resume();
        LoadingScreen.Load(Scenes.MENU_SCENE);
    }
}
