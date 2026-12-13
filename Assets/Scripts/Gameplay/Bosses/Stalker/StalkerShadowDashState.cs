using UnityEngine;

// Quick dash through the player, repeated several times when the Stalker is agitated.
public class StalkerShadowDashState : BossState
{
    private enum Phase { Telegraph, Dash, Pause }

    private readonly StalkerBoss stalker;
    private Phase phase;
    private float timer;
    private int dashesRemaining;
    private Vector2 dashDestination;

    public StalkerShadowDashState(StalkerBoss stalker, BossStateMachine stateMachine) : base(stalker, stateMachine)
    {
        this.stalker = stalker;
    }

    public override void Enter()
    {
        dashesRemaining = stalker.DashCount;
        BeginTelegraph();
    }

    public override void Tick()
    {
        if (phase == Phase.Dash) return;

        timer -= Time.deltaTime;

        if (phase == Phase.Pause)
        {
            if (timer <= 0f) BeginTelegraph();
            return;
        }

        // The aim is locked shortly before the dash, so the player has time to dodge
        if (timer > stalker.DashAimLockTime)
        {
            AimAtTarget();
        }

        if (timer <= 0f)
        {
            phase = Phase.Dash;
            stalker.SetPrototypeColor(Color.white);
        }
    }

    public override void FixedTick()
    {
        if (phase != Phase.Dash) return;
        if (!stalker.MoveTowards(dashDestination, stalker.DashSpeed)) return;

        dashesRemaining--;
        if (dashesRemaining > 0)
        {
            phase = Phase.Pause;
            timer = stalker.TimeBetweenDashes;
            stalker.RestoreDefaultColor();
        }
        else
        {
            stateMachine.ChangeState(stalker.ProwlState);
        }
    }

    public override void Exit()
    {
        stalker.RestoreDefaultColor();
    }

    private void BeginTelegraph()
    {
        phase = Phase.Telegraph;
        timer = stalker.DashTelegraphTime;
        stalker.SetPrototypeColor(new Color(0.65f, 0.2f, 1f));
        AimAtTarget();
    }

    private void AimAtTarget()
    {
        stalker.FaceTarget();

        Vector2 origin = stalker.Rb.position;
        Vector2 toTarget = stalker.Target != null ? (Vector2)stalker.Target.position - origin : Vector2.right;
        // The dash ends behind the player, not right on him
        dashDestination = origin + toTarget.normalized * (toTarget.magnitude + stalker.DashOvershoot);
    }
}
