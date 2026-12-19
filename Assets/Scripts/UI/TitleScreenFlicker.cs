using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Volume))]
public class TitleScreenFlicker : MonoBehaviour
{
    [SerializeField] private float baseIntensity = 1.1f;
    [SerializeField] private float variation = 2.6f;  // How much the intensity changes
    [SerializeField] private float swaySpeed = 1.5f;  // How much the noise changes with time

    private Bloom bloom;
    private float seed;

    private void Awake()
    {
        if (!GetComponent<Volume>().profile.TryGet(out bloom))
        {
            Debug.LogWarning("[TitleScreenFlicker] No Bloom override in hte Volume profile.", this);
            enabled = false;
            return;
        }
        seed = Random.value * 100f;  // Set a random seed value for the noise
    }

    private void Update()
    {
        float sway = Mathf.PerlinNoise(seed, Time.unscaledTime * swaySpeed);  // Use perlin noise to get a random intensity modifier changing with time

        bloom.intensity.Override(Mathf.Max(0f, baseIntensity + sway * variation));
    }
}
