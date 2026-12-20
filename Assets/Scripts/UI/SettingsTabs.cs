using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsTabs : MonoBehaviour
{
    [Serializable]
    private struct Tab
    {
        public Button button;
        public GameObject page;
        public GameObject underline;
    }

    [SerializeField] private Tab[] tabs;

    private void Awake()
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i;
            tabs[i].button.onClick.AddListener(() => Show(index));
        }
    }

    private void OnEnable() => Show(0);

    private void Show(int index)
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            tabs[i].page.SetActive(i == index);
            tabs[i].underline.SetActive(i == index);
        }
    }
}
