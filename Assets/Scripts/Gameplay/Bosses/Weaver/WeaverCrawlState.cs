using UnityEngine;

// Default state. The Weaver crawls around the arena, drops webs and picks its next attack.
public class WeaverCrawlState : BossState
{
    private readonly WeaverBoss weaver;
    private float turnCheckTimer;
    private float webDropTimer;
    private float attackTimer;

    public WeaverCrawlState(WeaverBoss weaver, BossStateMachine stateMachine) : base(weaver, stateMachine)
    {
        this.weaver = weaver;
    }

    public override void Enter()
    {
        weaver.EnableBossCameraZoom();
        weaver.RestoreDefaultColor();
        ResetTurnTimer();
        ResetWebDropTimer();
        ResetAttackTimer();
    }

    public override void Tick()
    {
        if (weaver.CanSwipe && weaver.DistanceToTarget() <= weaver.SwipeTriggerRange)
        {
            stateMachine.ChangeState(weaver.SwipeState);
            return;
        }

        turnCheckTimer -= Time.deltaTime;
        if (turnCheckTimer <= 0f)
        {
            if (Random.value < weaver.DirectionFlipChance)
            {
                weaver.Crawler.ReverseDirection();
            }
            ResetTurnTimer();
        }

        webDropTimer -= Time.deltaTime;
        if (webDropTimer <= 0f)
        {
            weaver.TrySpawnWebAtCurrentPosition();
            ResetWebDropTimer();
        }

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            ChooseRangedAttack();
        }
    }

    public override void FixedTick()
    {
        weaver.Crawler.MoveAlongPerimeter(weaver.CrawlSpeed, Time.fixedDeltaTime);
        weaver.AlignFacingToDirection(weaver.Crawler.MoveDirection);
    }

    private void ChooseRangedAttack()
    {
        // Prefers webs when there are only a few of them in the arena
        float webVolleyChance = weaver.ActiveWebCount < 4 ? 0.6f : 0.4f;
        if (Random.value < webVolleyChance)
        {
            stateMachine.ChangeState(weaver.WebVolleyState);
        }
        else
        {
            stateMachine.ChangeState(weaver.CrystalBarrageState);
        }
    }

    private void ResetTurnTimer()
    {
        turnCheckTimer = Random.Range(weaver.CrawlSegmentDurationRange.x, weaver.CrawlSegmentDurationRange.y);
    }

    private void ResetWebDropTimer()
    {
        webDropTimer = Random.Range(weaver.WebDropIntervalRange.x, weaver.WebDropIntervalRange.y);
    }

    private void ResetAttackTimer()
    {
        attackTimer = Random.Range(weaver.AttackIntervalRange.x, weaver.AttackIntervalRange.y);
    }
}