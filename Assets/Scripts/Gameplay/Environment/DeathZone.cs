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
        damageAudio.spatialBlend = 0f;
        damageAudio.volume = 0.65f;
        damageAudio.priority = 0;
        damageAudio.clip = damageSound;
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
