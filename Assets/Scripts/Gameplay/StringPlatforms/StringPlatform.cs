using UnityEngine;

public class StringPlatform : MonoBehaviour
{
    [SerializeField] private float bounceHeight = 6f;
    [SerializeField] private float minTopNormal = 0.5f;

    AudioSource bounceAudio;

    void Awake()
    {
        bounceAudio = gameObject.AddComponent<AudioSource>();
        bounceAudio.playOnAwake = false;
        bounceAudio.clip = Resources.Load<AudioClip>("Audio/Bounce");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.TryGetComponent(out PlayerMovement player))
        {
            return;
        }

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y <= -minTopNormal)
            {
                player.Bounce(bounceHeight);
                if (player.State == PlayerMovement.PlayerState.Normal)
                {
                    bounceAudio.PlayOneShot(bounceAudio.clip, SoundSettings.GetVolume(SoundChannel.Player));
                }

                return;
            }
        }
    }
}
