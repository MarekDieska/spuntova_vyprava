using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DisplaySettings : MonoBehaviour
{
    [SerializeField] private Button fullscreenButton;
    [SerializeField] private TMP_Text fullscreenValue;
    [SerializeField] private Button resolutionButton;
    [SerializeField] private TMP_Text resolutionValue;
    [SerializeField] private Button applyButton;

    private Resolution[] resolutions;
    private int resolutionIndex;
    private bool fullscreen;

    private void Awake()
    {
        resolutions = Screen.resolutions.GroupBy(r => (r.width, r.height)).Select(g => g.First()).ToArray();
        fullscreenButton.onClick.AddListener(ToggleFullscreen);
        resolutionButton.onClick.AddListener(NextResolution);
        applyButton.onClick.AddListener(Apply);
    }

    private void OnEnable()
    {
        fullscreen = Screen.fullScreen;
        resolutionIndex = Math.Max(0, Array.FindIndex(resolutions, r => r.width == Screen.width && r.height == Screen.height));
        UpdateTexts();
    }

    private void ToggleFullscreen()
    {
        fullscreen = !fullscreen;
        UpdateTexts();
    }

    private void NextResolution()
    {
        resolutionIndex = (resolutionIndex + 1) % resolutions.Length;
        UpdateTexts();
    }

    private void Apply()
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, fullscreen);
    }

    private void UpdateTexts()
    {
        Resolution resolution = resolutions[resolutionIndex];
        fullscreenValue.text = fullscreen ? "ON" : "OFF";
        resolutionValue.text = $"{resolution.width} x {resolution.height}";
    }
}
