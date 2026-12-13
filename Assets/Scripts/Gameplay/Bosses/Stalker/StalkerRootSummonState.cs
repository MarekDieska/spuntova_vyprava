using UnityEngine;

// Summons roots together with nests or pods. The Stalker stays on the ground for a while after it, which gives the player time to hit him.
public class StalkerRootSummonState : BossState
{
    private enum Phase { Descend, Cast, Recover }

    // Safety limit, the cast starts even if he cannot reach the ground
    private const float MaxDescendTime = 2f;

    private readonly StalkerBoss stalker;
    private Phase phase;
    private float timer;
    private Vector2 groundedPosition;

    public StalkerRootSummonState(StalkerBoss stalker, BossStateMachine stateMachine) : base(stalker, stateMachine)
    {
        this.stalker = stalker;
    }

    public override void Enter()
    {
        phase = Phase.Descend;
        timer = MaxDescendTime;
        groundedPosition = stalker.GetGroundedPosition();
        stalker.FaceTarget();
        stalker.SetPrototypeColor(new Color(0.45f, 0.3f, 0.1f));
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        switch (phase)
        {
            case Phase.Descend:
                BeginCast();
                break;

            case Phase.Cast:
                stalker.SpawnRootsAroundTarget();
                stalker.SpawnHazards();

                phase = Phase.Recover;
                timer = stalker.RootRecoveryTime;
                stalker.SetPrototypeColor(new Color(0.3f, 0.45f, 0.2f));
                break;

            case Phase.Recover:
                stateMachine.ChangeState(stalker.ProwlState);
                break;
        }
    }

    public override void FixedTick()
    {
        if (phase == Phase.Descend && stalker.MoveTowards(groundedPosition, stalker.RootDescendSpeed))
        {
            BeginCast();
        }
    }

    public override void Exit()
    {
        stalker.RestoreDefaultColor();
    }

    private void BeginCast()
    {
        phase = Phase.Cast;
        timer = stalker.RootCastTime;
        stalker.SetPrototypeColor(new Color(0.9f, 0.5f, 0.1f));
    }
}
