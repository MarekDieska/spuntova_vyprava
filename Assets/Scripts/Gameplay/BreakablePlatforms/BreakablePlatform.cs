using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class BreakablePlatform : MonoBehaviour
{
    [SerializeField] private float breakDelay = 1f;
    [SerializeField] private float minTopNormal = 0.5f;
    [SerializeField] private bool respawn = true;
    [SerializeField] private float respawnDelay = 3f;
    [SerializeField] private float animationDelay = 0.5f;

    private bool isBreaking;
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private AudioSource slipAudio;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        slipAudio = gameObject.AddComponent<AudioSource>();
        slipAudio.playOnAwake = false;
        slipAudio.clip = Resources.Load<AudioClip>("Audio/LeafSlip");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryBreak(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryBreak(collision);
    }

    private void TryBreak(Collision2D collision)
    {
        if (isBreaking || !collision.collider.TryGetComponent<PlayerMovement>(out _))
        {
            return;
        }

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y <= -minTopNormal)
            {
                isBreaking = true;
                StartCoroutine(Break());
                return;
            }
        }
    }

    private IEnumerator Break()
    {
        yield return new WaitForSeconds(breakDelay);

        boxCollider.enabled = false;
        slipAudio.volume = SoundSettings.GetVolume(SoundChannel.Player);
        slipAudio.Play();
        if (animator != null)
        {
            animator.SetBool(Anims.LEAF_USED, true);
        }

        if (!respawn)
        {
            yield break;
        }

        yield return new WaitForSeconds(respawnDelay);

        if (animator != null)
        {
            animator.SetBool(Anims.LEAF_USED, false);
        }

        yield return new WaitForSeconds(animationDelay);

        boxCollider.enabled = true;
        isBreaking = false;
    }

    public void ResetPlatform()
    {
        StopAllCoroutines();
        isBreaking = false;
        gameObject.SetActive(true);
        spriteRenderer.enabled = true;
        boxCollider.enabled = true;

        if (animator != null)
        {
            animator.SetBool(Anims.LEAF_USED, false);
        }
    }
}
