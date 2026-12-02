using TMPro;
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
            infoText.text = $"{title}/n Empty";
            playButtonText.text = "New Game";
            playButton.gameObject.SetActive(true);
            deleteButton.gameObject.SetActive(false);
            return;
        }

        SaveData data = SaveSystem.ReadSlot(slot);
        if (data == null)
        {
            infoText.text = $"{title}/nCorrupted save";
            playButton.gameObject.SetActive(false);
            deleteButton.gameObject.SetActive(true);
            return;
        }

        string progress = data.savePointId < 0 ? "Just started" : $"Save point {data.savePointId}";
        infoText.text = $"{title}/n{progress}/nAbilities: {(AbilityType)data.unlockedAbilities}";
        playButtonText.text = "Continue";
        playButton.gameObject.SetActive(true);
        deleteButton.gameObject.SetActive(true);
    }

    private void OnPlayClicked()
    {
        bool ready = SaveSystem.SlotExists(slot)
            ? SaveSystem.LoadSlot(slot)
            : SaveSystem.StartNewGame(slot);

        if (!ready)
        {
            Refresh();
            return;
        }

        SceneManager.LoadScene(gameSceneName);
    }

    private void OnDeleteClicked()
    {
        SaveSystem.DeleteSlot(slot);
        Refresh();
    }
}
