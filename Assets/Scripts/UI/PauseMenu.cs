using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject mainPanel;
    [SerializeField] GameObject settingsPanel;
    [SerializeField] GameObject audioPanel;
    [SerializeField] GameObject background;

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
        SceneManager.LoadScene(Scenes.MENU_SCENE);
    }
}
