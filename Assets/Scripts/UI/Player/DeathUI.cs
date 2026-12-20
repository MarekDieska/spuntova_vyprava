using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Screen shown after the player dies, with the option to respawn or return to the menu.
public class DeathUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private Button respawnButton;
    [SerializeField] private Button quitToMenuButton;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private SaveLoader saveLoader;

    private void Awake()
    {
        saveLoader = FindFirstObjectByType<SaveLoader>();
        if (deathPanel != null)
            deathPanel.SetActive(false);

        if (respawnButton != null)
            respawnButton.onClick.AddListener(OnRespawnClicked);

        if (quitToMenuButton != null)
            quitToMenuButton.onClick.AddListener(OnQuitToMenuClicked);
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnDeathAction += ShowDeathUI;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnDeathAction -= ShowDeathUI;
    }

    public bool IsOpen => deathPanel != null && deathPanel.activeSelf;

    private void ShowDeathUI()
    {
        if (deathPanel != null)
            deathPanel.SetActive(true);
        if (respawnButton != null)
            EventSystem.current.SetSelectedGameObject(respawnButton.gameObject);
        Time.timeScale = 0f;  // freeze time while the death panel is open
    }

    private void OnRespawnClicked()
    {
        if (saveLoader != null && saveLoader.RespawnAtSavePoint)
        {
            saveLoader.ReloadFromSave();  // reload the scene at last save point
            return;
        }

        Time.timeScale = 1f;  // resume time scale before respawning
        if (deathPanel != null)
            deathPanel.SetActive(false);

        if (playerHealth != null)
            playerHealth.RespawnAfterDeath();
    }

    private void OnQuitToMenuClicked()
    {
        Time.timeScale = 1f;
        LoadingScreen.Load(mainMenuSceneName);
    }
}
