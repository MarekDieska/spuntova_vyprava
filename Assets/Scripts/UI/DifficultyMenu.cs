using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DifficultyMenu : MonoBehaviour
{
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text hpLabel;
    [SerializeField] private Button confirmButton;

    private int slot;
    private string sceneName;

    private void Awake()
    {
        hpSlider.onValueChanged.AddListener(UpdateLabel);
        confirmButton.onClick.AddListener(OnConfirmClicked);
    }

    public void Open(int slot, string sceneName)
    {
        this.slot = slot;
        this.sceneName = sceneName;
        UpdateLabel(hpSlider.value);
    }

    private void UpdateLabel(float value) => hpLabel.text = Mathf.RoundToInt(value).ToString();

    private void OnConfirmClicked()
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[Difficulty Menu] Scene '{sceneName}' cannot be loaded.");
            return;
        }

        int maxHp = Mathf.RoundToInt(hpSlider.value);
        if (!SaveSystem.StartNewGame(slot, sceneName, maxHp)) return;

        SceneManager.LoadScene(sceneName);
    }
}
