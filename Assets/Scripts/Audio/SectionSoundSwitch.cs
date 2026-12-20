using UnityEngine;

public class SectionSoundSwitch : MonoBehaviour
{
    [SerializeField] CameraController2D cameraController;
    [SerializeField] BoxCollider2D startSection;
    [SerializeField] PlayerFootsteps footsteps;
    [SerializeField] AudioSource ambience;
    [SerializeField] AudioSource music;

    [Header("Sounds after the start section")]
    [SerializeField] AudioClip footstepSound;
    [SerializeField] AudioClip landingSound;
    [SerializeField] AudioClip ambienceSound;
    [SerializeField] AudioClip musicSound;

    void Update()
    {
        if (cameraController.LevelBounds == startSection)
            return;

        footsteps.SetSounds(footstepSound, landingSound);
        Play(ambience, ambienceSound);
        Play(music, musicSound);
        enabled = false;
    }

    void Play(AudioSource source, AudioClip clip)
    {
        source.clip = clip;

        if (clip != null)
            source.Play();
        else
            source.Stop();
    }
}
