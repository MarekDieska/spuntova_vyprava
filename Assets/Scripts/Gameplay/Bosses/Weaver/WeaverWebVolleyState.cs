using UnityEngine;

// Ranged attack, fires a fan of web projectiles at the player.
public class WeaverWebVolleyState : BossState
{
    private readonly WeaverBoss weaver;
    private float telegraphTimer;

    public WeaverWebVolleyState(WeaverBoss weaver, BossStateMachine stateMachine) : base(weaver, stateMachine)
    {
        this.weaver = weaver;
    }

    public override void Enter()
    {
        weaver.FaceTargetOnSurface();
        weaver.SetPrototypeColor(new Color(0.85f, 0.85f, 1f));

        telegraphTimer = weaver.WebVolleyTelegraphTime;
    }

    public override void Tick()
    {
        telegraphTimer -= Time.deltaTime;
        if (telegraphTimer > 0f) return;

        FireWebFan();
        stateMachine.ChangeState(weaver.CrawlState);
    }

    public override void Exit()
    {
        weaver.RestoreDefaultColor();
    }

    private void FireWebFan()
    {
        if (weaver.WebProjectilePrefab == null) return;

        Vector2 origin = weaver.FirePoint.position;
        Vector2 centerDir = ((Vector2)weaver.Target.position - origin).normalized;

        int count = Mathf.Max(1, weaver.WebShotsPerVolley);
        float totalSpread = weaver.WebFanAngle;

        for (int i = 0; i < count; i++)
        {
            // Spread the shots evenly across the fan, a single shot goes straight to the player
            float t = count == 1 ? 0.5f : (float)i / (count - 1);
            float angle = Mathf.Lerp(-totalSpread * 0.5f, totalSpread * 0.5f, t);
            Vector2 dir = Quaternion.Euler(0f, 0f, angle) * centerDir;

            WebProjectile shot = Object.Instantiate(weaver.WebProjectilePrefab, origin, Quaternion.identity);
            shot.Initialize(dir, weaver.gameObject, weaver);
        }
    }
}