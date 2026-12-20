using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuArrow : MonoBehaviour
{
    [SerializeField] private TMP_Text arrow;
    [SerializeField] private float sizeRatio = 0.66f;

    private void LateUpdate()
    {
        GameObject selected = EventSystem.current.currentSelectedGameObject;
        MenuOption option = selected != null ? selected.GetComponent<MenuOption>() : null;

        arrow.enabled = option != null && option.isActiveAndEnabled && option.Label.textInfo.characterCount > 0;
        if (!arrow.enabled) return;

        TMP_Text label = option.Label;
        RectTransform labelRect = label.rectTransform;
        arrow.fontSize = label.fontSize * sizeRatio;
        arrow.rectTransform.position = labelRect.TransformPoint(label.textBounds.min.x, labelRect.rect.center.y, 0f);
    }
}
