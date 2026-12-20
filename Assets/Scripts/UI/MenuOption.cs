using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuOption : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private Color normalColor = new Color(0.56f, 0.54f, 0.66f);
    [SerializeField] private Color highlightColor = Color.white;

    public TMP_Text Label => label;

    public void OnPointerEnter(PointerEventData eventData)
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    private void Update()
    {
        bool selected = EventSystem.current.currentSelectedGameObject == gameObject;
        label.color = selected ? highlightColor : normalColor;
    }
}
