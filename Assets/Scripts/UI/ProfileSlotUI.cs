using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ProfileSlotUI : MonoBehaviour
{
    [SerializeField] private int slot;
    [SerializeField] private string gameSceneName = "Stage_1";
    
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private Button playButton;
    [SerializeField] private TMP_Text playButtonText;
    [SerializeField] private Button deleteButton;

    private void Awake()
    {
        playButton.onClick.AddListener(OnPlayClicked);
        deleteButton.onClick.AddListener(OnDeleteClicked);
    }

    private void OnEnable() => Refresh();

    private void Refresh()
    {
        string title = $"Profile {slot + 1}";

        if (!SaveSystem.SlotExists(slot))
        {
            infoText.text = $"{title}";
            playButtonText.text = "NEW GAME";
            playButton.gameObject.SetActive(true);
            deleteButton.gameObject.SetActive(false);
            return;
        }

        SaveData data = SaveSystem.ReadSlot(slot);
        if (data == null)
        {
            infoText.text = $"Corrupted save";
            playButton.gameObject.SetActive(false);
            deleteButton.gameObject.SetActive(true);
            return;
        }

        infoText.text = $"{title}";
        playButtonText.text = "CONTINUE";
        playButton.gameObject.SetActive(true);
        deleteButton.gameObject.SetActive(true);
    }

    private void OnPlayClicked()
    {
        bool ready = SaveSystem.SlotExists(slot)
            ? SaveSystem.LoadSlot(slot)
            : SaveSystem.StartNewGame(slot, gameSceneName);

        if (!ready)
        {
            Refresh();
            return;
        }

        string sceneToLoad = SaveSystem.Current.sceneName;
        if (string.IsNullOrEmpty(sceneToLoad) || !Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            Debug.LogWarning($"[ProfileSlotUI] Scene '{sceneToLoad}' can't be loaded.");
            sceneToLoad = gameSceneName;
        }

        SceneManager.LoadScene(sceneToLoad);
    }

    private void OnDeleteClicked()
    {
        SaveSystem.DeleteSlot(slot);
        Refresh();
    }
}
