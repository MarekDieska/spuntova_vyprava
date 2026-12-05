
using UnityEngine;

public class DeathZone : MonoBehaviour
{

    [SerializeField] private int damageAmount = 1;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private bool shouldRespawn = true;
    [SerializeField] private bool alignForegroundThorns = true;

    public bool AlignForegroundThorns => alignForegroundThorns;

    private AudioSource damageAudio;

    private void Awake()
    {
        damageAudio = gameObject.AddComponent<AudioSource>();
        damageAudio.playOnAwake = false;
        damageAudio.spatialBlend = 0f;
        damageAudio.volume = 0.65f;
        damageAudio.priority = 0;
        if (damageSound == null && shouldRespawn)
        {
            damageSound = Resources.Load<AudioClip>("Audio/damage");
        }
        damageAudio.clip = damageSound;
        if (damageSound != null)
        {
            damageSound.LoadAudioData();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!enabled)
        {
            return;
        }
        if (other.TryGetComponent(out IDamageable damageable))
        {
            if (damageSound != null)
            {
                damageAudio.Play();
            }
            damageable.TakeDamage(damageAmount);
        }
        if (other.TryGetComponent(out PlayerHealth playerHealth) && shouldRespawn)
        {
            playerHealth.Respawn();
        }
    }
}

