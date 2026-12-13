using UnityEngine;

// Melee attack. The Stalker runs at the player and swings the antlers in an arc.
public class StalkerAntlerSweepState : BossState
{
    private enum Phase { Approach, Charge, Sweep, Pause }

    private readonly StalkerBoss stalker;
    private Phase phase;
    private float timer;
    private int sweepsRemaining;
    private float sweepSide;
    private Vector2 sweepDirection;

    public StalkerAntlerSweepState(StalkerBoss stalker, BossStateMachine stateMachine) : base(stalker, stateMachine)
    {
        this.stalker = stalker;
    }

    public override void Enter()
    {
        sweepsRemaining = stalker.SweepCount;
        sweepSide = 1f;
        phase = Phase.Approach;
        timer = stalker.MaxApproachTime;
        SetHitboxActive(false);
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;

        switch (phase)
        {
            case Phase.Approach:
                stalker.FaceTarget();
                if (stalker.DistanceToTarget() <= stalker.SweepTriggerRange)
                {
                    phase = Phase.Charge;
                    timer = stalker.SweepChargeTime;
                    stalker.SetPrototypeColor(Color.yellow);
                }
                // The player got away, give up and choose another attack
                else if (timer <= 0f)
                {
                    stateMachine.ChangeState(stalker.ProwlState);
                }
                break;

            case Phase.Charge:
                if (timer <= 0f) BeginSweep();
                break;

            case Phase.Sweep:
                UpdateSweepRotation();
                if (timer <= 0f) EndSweep();
                break;

            case Phase.Pause:
                if (timer <= 0f) BeginSweep();
                break;
        }
    }

    public override void FixedTick()
    {
        if (phase == Phase.Approach && stalker.Target != null)
        {
            stalker.MoveTowards(stalker.Target.position, stalker.SweepApproachSpeed);
        }
        else if (phase == Phase.Sweep)
        {
            stalker.MoveTowards(stalker.Rb.position + sweepDirection, stalker.SweepLungeSpeed);
        }
    }

    public override void Exit()
    {
        SetHitboxActive(false);
        stalker.StartSweepCooldown();
        stalker.RestoreDefaultColor();
    }

    private void BeginSweep()
    {
        stalker.FaceTarget();
        sweepDirection = ((Vector2)stalker.Target.position - stalker.Rb.position).normalized;

        phase = Phase.Sweep;
        timer = stalker.SweepDuration;
        stalker.SetPrototypeColor(Color.white);

        UpdateSweepRotation();
        SetHitboxActive(true);
    }

    private void UpdateSweepRotation()
    {
        float progress = 1f - Mathf.Clamp01(timer / stalker.SweepDuration);
        float halfArc = stalker.SweepArc * 0.5f * sweepSide;
        stalker.AimSweep(sweepDirection, Mathf.Lerp(halfArc, -halfArc, progress));
    }

    private void EndSweep()
    {
        SetHitboxActive(false);
        sweepsRemaining--;
        // Every next swing goes from the opposite side
        sweepSide *= -1f;

        if (sweepsRemaining > 0)
        {
            phase = Phase.Pause;
            timer = stalker.TimeBetweenSweeps;
            stalker.SetPrototypeColor(Color.yellow);
        }
        else
        {
            stateMachine.ChangeState(stalker.ProwlState);
        }
    }

    private void SetHitboxActive(bool active)
    {
        if (stalker.SweepHitbox != null)
            stalker.SweepHitbox.SetActive(active);
    }
}
