using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Arena object that damages the boss on contact. It has to be activated first, usually by charging it with light.
[RequireComponent(typeof(Collider2D))]
public class BossHazard : MonoBehaviour
{
    public event Action OnBossHit;
    // Used up, either by hitting the boss or by missing him
    public event Action OnHazardExpended;
    public event Action OnHazardReformed;

    [Header("Hazard Settings")]
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private bool autoReform = false;
    [SerializeField] private bool reformOnMiss = false;
    [SerializeField] private float reformDelay = 5f;
    [SerializeField] private UnityEvent<bool> OnHazardAvailableLevelEvent;

    public float ReformDelay => reformDelay;
    public bool IsActive { get; private set; }
    public bool IsSpent { get; private set; }

    private Collider2D hazardCollider;
    private TemporalLightCharger lightCharger;

    private void Awake()
    {
        hazardCollider = GetComponent<Collider2D>();
        hazardCollider.isTrigger = true;

        lightCharger = GetComponent<TemporalLightCharger>();
        IsActive = false;
        IsSpent = false;
    }

    private void OnEnable()
    {
        if (lightCharger != null)
            lightCharger.OnChargeStateChangedAction += SetActive;
    }

    private void OnDisable()
    {
        if (lightCharger != null)
            lightCharger.OnChargeStateChangedAction -= SetActive;
    }

    public void SetActive(bool active)
    {
        if (IsSpent) return;
        IsActive = active;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamageBoss(other);
    }

    // Needed when the hazard becomes active while the boss is already touching it
    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamageBoss(other);
    }

    private void TryDamageBoss(Collider2D other)
    {
        if (!IsActive || IsSpent) return;

        BossBase boss = other.GetComponentInParent<BossBase>();
        if (boss == null || boss.IsDead) return;

        int hpBefore = boss.CurrentHp;
        boss.TakeDamage(damageAmount);

        // The boss can ignore the damage (not agitated, hit stun), the hazard is used up only by a real hit
        if (boss.CurrentHp < hpBefore)
        {
            IsActive = false;
            IsSpent = true;
            lightCharger.ResetCharger();
            hazardCollider.enabled = false;
            OnBossHit?.Invoke();
            OnHazardExpended?.Invoke();
            OnHazardAvailableLevelEvent?.Invoke(false);
            if (autoReform)
            {
                StartCoroutine(AutoReformRoutine());
            }
        }
    }
    // Uses up the hazard when it missed the boss, e.g. a crystal that fell on the ground
    public void SpendWithoutHit()
    {
        if (IsSpent) return;

        IsActive = false;
        IsSpent = true;
        if (lightCharger != null) lightCharger.ResetCharger();
        hazardCollider.enabled = false;

        OnHazardExpended?.Invoke();
        OnHazardAvailableLevelEvent?.Invoke(false);

        if (autoReform || reformOnMiss)
        {
            StartCoroutine(AutoReformRoutine());
        }
    }
    private IEnumerator AutoReformRoutine()
    {
        yield return new WaitForSeconds(reformDelay);
        Reform();
    }
    public void Reform()
    {
        StopAllCoroutines();
        IsSpent = false;
        IsActive = false;

        lightCharger.ResetCharger();
        hazardCollider.enabled = true;

        OnHazardReformed?.Invoke();
        OnHazardAvailableLevelEvent?.Invoke(true);
    }
}