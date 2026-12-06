using UnityEngine;

public class WeaverSwipeState : BossState
{
    private readonly WeaverBoss weaver;
    private float timer;
    private int swipesRemaining;
    private bool isCharging;
    private bool hitboxActive;

    public WeaverSwipeState(WeaverBoss weaver, BossStateMachine stateMachine) : base(weaver, stateMachine)
    {
        this.weaver = weaver;
    }

    public override void Enter()
    {
        weaver.FaceTargetOnSurface();
        weaver.AimSwipeAtTarget();

        isCharging = true;
        hitboxActive = false;
        swipesRemaining = weaver.SwipeCount;
        timer = weaver.SwipeChargeTime;

        weaver.SetPrototypeColor(Color.yellow);
        if (weaver.SwipeHitbox != null)
            weaver.SwipeHitbox.SetActive(false);
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;

        if (isCharging)
        {
            if (timer <= 0f)
            {
                isCharging = false;
                TriggerSingleSwipe();
            }
            return;
        }

        if (timer <= 0f)
        {
            if (hitboxActive)
            {
                hitboxActive = false;
                if (weaver.SwipeHitbox != null)
                    weaver.SwipeHitbox.SetActive(false);
                weaver.RestoreDefaultColor();

                swipesRemaining--;
                if (swipesRemaining > 0)
                {
                    timer = weaver.TimeBetweenSwipes;
                }
                else
                {
                    stateMachine.ChangeState(weaver.CrawlState);
                }
            }
            else
            {
                weaver.FaceTargetOnSurface();
                TriggerSingleSwipe();
            }
        }
    }

    public override void FixedTick()
    {
        if (hitboxActive)
        {
            weaver.Crawler.MoveAlongPerimeter(weaver.SwipeLungeSpeed, Time.fixedDeltaTime);
        }
    }

    private void TriggerSingleSwipe()
    {
        weaver.AimSwipeAtTarget();

        hitboxActive = true;
        timer = weaver.TimeBetweenSwipes;
        weaver.SetPrototypeColor(Color.white);

        if (weaver.SwipeHitbox != null)
            weaver.SwipeHitbox.SetActive(true);

        Vector2 facingDir = weaver.transform.right * (weaver.IsFacingRight ? 1f : -1f);
        if (Vector2.Dot(weaver.Crawler.MoveDirection, facingDir) < 0f)
        {
            weaver.Crawler.ReverseDirection();
        }
    }

    public override void Exit()
    {
        if (weaver.SwipeHitbox != null)
            weaver.SwipeHitbox.SetActive(false);

        weaver.StartSwipeCooldown();
        weaver.RestoreDefaultColor();
    }
}