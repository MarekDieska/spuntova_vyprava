using UnityEngine;

public class EncounterMusic : MonoBehaviour
{
    [SerializeField] AudioClip bossMusic;

    const float BattleGain = 0.232f;

    AudioSource level;
    AudioSource battle;
    float baseVolume;

    void Awake()
    {
        level = GetComponent<AudioSource>();
        baseVolume = level.volume;

        battle = gameObject.AddComponent<AudioSource>();
        battle.playOnAwake = false;
        battle.loop = true;
        battle.clip = bossMusic;
    }

    void Start()
    {
        BossEncounterTrigger[] encounters = FindObjectsByType<BossEncounterTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        for (int i = 0; i < encounters.Length; i++)
        {
            encounters[i].OnEncounterStarted += BeginBattle;
            encounters[i].OnEncounterEnded += EndBattle;
        }
    }

    void Update()
    {
        level.volume = baseVolume * SoundSettings.GetVolume(SoundChannel.Music);
        battle.volume = level.volume * BattleGain;
    }

    void BeginBattle()
    {
        level.Pause();
        battle.Play();
    }

    void EndBattle()
    {
        battle.Stop();
        level.UnPause();
    }
}
