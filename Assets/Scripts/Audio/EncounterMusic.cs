using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EncounterMusic : MonoBehaviour
{
    [SerializeField] private AudioClip battleClip;
    private const float FadeSeconds = 2f;
    // The battle recording measures 12.7 LU louder than the level track.
    private const float BattleGain = 0.232f;

    private AudioSource level;
    private AudioSource battle;
    private BossEncounterTrigger[] encounters;
    private float baseVolume;
    private float mix;
    private float targetMix;

    private void Awake()
    {
        level = GetComponent<AudioSource>();
        baseVolume = level.volume;
        battle = gameObject.AddComponent<AudioSource>();
        battle.playOnAwake = false;
        battle.loop = true;
        battle.clip = battleClip;
        battle.outputAudioMixerGroup = level.outputAudioMixerGroup;
    }

    private void OnEnable()
    {
        encounters = FindObjectsByType<BossEncounterTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var encounter in encounters)
        {
            encounter.OnEncounterStarted += BeginBattle;
            encounter.OnEncounterEnded += EndBattle;
        }
        SoundSettings.Changed += ApplyVolumes;
        ApplyVolumes();
    }

    private void OnDisable()
    {
        foreach (var encounter in encounters)
        {
            if (encounter == null) continue;
            encounter.OnEncounterStarted -= BeginBattle;
            encounter.OnEncounterEnded -= EndBattle;
        }
        SoundSettings.Changed -= ApplyVolumes;
        battle.Stop();
        level.UnPause();
        mix = targetMix = 0f;
        ApplyVolumes();
    }

    private void BeginBattle()
    {
        if (battle.clip == null) return;
        targetMix = 1f;
        if (!battle.isPlaying) battle.Play();
    }

    private void EndBattle()
    {
        targetMix = 0f;
        if (mix == 0f) battle.Stop();
        level.UnPause();
        if (!level.isPlaying) level.Play();
    }

    private void Update()
    {
        if (mix == targetMix) return;
        mix = Mathf.MoveTowards(mix, targetMix, Time.unscaledDeltaTime / FadeSeconds);
        ApplyVolumes();
        if (mix == 1f) level.Pause();
        if (mix == 0f) battle.Stop();
    }

    private void ApplyVolumes()
    {
        float volume = baseVolume * SoundSettings.GetVolume(SoundChannel.Music);
        float angle = mix * Mathf.PI * 0.5f;
        level.volume = volume * Mathf.Cos(angle);
        battle.volume = volume * BattleGain * Mathf.Sin(angle);
    }
}
