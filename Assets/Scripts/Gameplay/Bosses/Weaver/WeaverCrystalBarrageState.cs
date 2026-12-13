using UnityEngine;

// Ranged attack, fires a fan of crystal shards at the player.
public class WeaverCrystalBarrageState : BossState
{
    private readonly WeaverBoss weaver;
    private float telegraphTimer;

    public WeaverCrystalBarrageState(WeaverBoss weaver, BossStateMachine stateMachine) : base(weaver, stateMachine)
    {
        this.weaver = weaver;
    }

    public override void Enter()
    {
        weaver.FaceTargetOnSurface();
        weaver.SetPrototypeColor(new Color(0.3f, 0.95f, 1f));

        telegraphTimer = weaver.CrystalTelegraphTime;
    }

    public override void Tick()
    {
        telegraphTimer -= Time.deltaTime;
        if (telegraphTimer > 0f) return;

        FireCrystalFan();
        stateMachine.ChangeState(weaver.CrawlState);
    }

    public override void Exit()
    {
        weaver.RestoreDefaultColor();
    }

    private void FireCrystalFan()
    {
        if (weaver.CrystalProjectilePrefab == null) return;

        Vector2 origin = weaver.FirePoint.position;
        Vector2 centerDir = ((Vector2)weaver.Target.position - origin).normalized;

        int count = Mathf.Max(1, weaver.CrystalShardCount);
        float totalSpread = weaver.CrystalFanAngle;

        for (int i = 0; i < count; i++)
        {
            // Spread the shots evenly across the fan, a single shot goes straight to the player
            float t = count == 1 ? 0.5f : (float)i / (count - 1);
            float angle = Mathf.Lerp(-totalSpread * 0.5f, totalSpread * 0.5f, t);
            Vector2 dir = Quaternion.Euler(0f, 0f, angle) * centerDir;

            CrystalShardProjectile shard = Object.Instantiate(weaver.CrystalProjectilePrefab, origin, Quaternion.identity);
            shard.Initialize(dir, weaver.gameObject);
        }
    }
}