using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [SerializeField] AudioClip damageSound;
    [SerializeField] bool shouldRespawn = true;
    public bool alignForegroundThorns = true;

    AudioSource damageAudio;

    void Awake()
    {
        if (damageSound == null && shouldRespawn == true)
        {
            damageSound = Resources.Load<AudioClip>("Audio/damage");
        }

        if (damageSound == null)
        {
            return;
        }

        damageSound.LoadAudioData();
        damageAudio = gameObject.AddComponent<AudioSource>();
        damageAudio.playOnAwake = false;
        damageAudio.priority = 0;
        damageAudio.clip = damageSound;
    }

    // Enable death zones in the section (fixes a bug where the death zones of a newly loaded section were disabled)
    public static void SetSectionEnabled(BoxCollider2D sectionBounds, bool state)
    {
        if (sectionBounds == null || sectionBounds.transform.parent == null) return;

        DeathZone[] zones = sectionBounds.transform.parent.GetComponentsInChildren<DeathZone>(true);
        for (int i = 0; i < zones.Length; i++)
        {
            zones[i].enabled = state;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (enabled == false)
        {
            return;
        }

        IDamageable damageable = other.GetComponent<IDamageable>();

        if (damageable != null)
        {
            if (damageAudio != null)
            {
                damageAudio.volume = 0.65f * SoundSettings.GetVolume(SoundChannel.Player);
                damageAudio.Play();
            }

            damageable.TakeDamage(1);
        }

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (shouldRespawn == true && playerHealth != null)
        {
            playerHealth.Respawn();
        }
    }
}
