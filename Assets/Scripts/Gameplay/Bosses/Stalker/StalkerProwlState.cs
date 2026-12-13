using UnityEngine;

// Default state. The Stalker roams the arena and picks the next attack.
public class StalkerProwlState : BossState
{
    private readonly StalkerBoss stalker;
    private Vector2 destination;
    private float attackTimer;

    public StalkerProwlState(StalkerBoss stalker, BossStateMachine stateMachine) : base(stalker, stateMachine)
    {
        this.stalker = stalker;
    }

    public override void Enter()
    {
        stalker.RestoreDefaultColor();
        destination = stalker.PickRoamPosition();
        attackTimer = Random.Range(stalker.AttackIntervalRange.x, stalker.AttackIntervalRange.y);
    }

    public override void Tick()
    {
        if (stalker.Target == null) return;
        stalker.FaceTarget();

        if (stalker.MustUseCataclysm)
        {
            stateMachine.ChangeState(stalker.CataclysmState);
            return;
        }

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            ChooseNextAttack();
        }
    }

    public override void FixedTick()
    {
        if (stalker.MoveTowards(destination, stalker.ProwlSpeed))
        {
            destination = stalker.PickRoamPosition();
        }
    }

    private void ChooseNextAttack()
    {
        // Nests and pods are the only way to hurt him, so they have to appear regularly
        if (stalker.MustSummonRoots)
        {
            stateMachine.ChangeState(stalker.RootSummonState);
            return;
        }

        stalker.RegisterAttack();

        if (stalker.CanUseCataclysm && Random.value < stalker.CalmCataclysmChance)
        {
            stateMachine.ChangeState(stalker.CataclysmState);
            return;
        }

        bool isClose = stalker.DistanceToTarget() <= stalker.SweepTriggerRange;
        if (stalker.CanSweep && (isClose || Random.value >= stalker.DashAttackChance))
        {
            stateMachine.ChangeState(stalker.AntlerSweepState);
        }
        else
        {
            stateMachine.ChangeState(stalker.ShadowDashState);
        }
    }
}
