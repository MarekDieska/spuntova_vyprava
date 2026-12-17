using TMPro;
using System;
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

    public static event Action<int, string> NewGameRequested; // Slot number, scene name

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => NewGameRequested = null;

    private void Awake()
    {
        playButton.onClick.AddListener(OnPlayClicked);
        deleteButton.onClick.AddListener(OnDeleteClicked);
    }

    private void OnEnable() => Refresh();

    private void Refresh()
    {
        string title = $"Profile {slot + 1}";

        // If there is no save slot for this profile yet, show new game
        if (!SaveSystem.SlotExists(slot))
        {
            infoText.text = $"{title}";
            playButtonText.text = "NEW GAME";
            playButton.gameObject.SetActive(true);
            deleteButton.gameObject.SetActive(false);
            return;
        }

        // If the save data cannot be read, show corrupted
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
        if (!SaveSystem.SlotExists(slot))
        {
            NewGameRequested?.Invoke(slot, gameSceneName);
            return;
        }

        if (!SaveSystem.LoadSlot(slot))
        {
            Refresh();
            return;
        }

        string sceneToLoad = SaveSystem.Current.sceneName;  // Set which scene to load
        if (string.IsNullOrEmpty(sceneToLoad) || !Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            Debug.LogWarning($"[ProfileSlotUI] Scene '{sceneToLoad}' cannot be loaded.");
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
