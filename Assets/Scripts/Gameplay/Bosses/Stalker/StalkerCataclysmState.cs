using UnityEngine;

// Strongest attack covering the whole arena: roots from the entire floor or waves of shadow echoes.
public class StalkerCataclysmState : BossState
{
    private enum Phase { Rise, Telegraph, Attack, Recover }

    // Safety limit, the attack starts even if he cannot reach the top of the arena
    private const float MaxRiseTime = 1.5f;
    private const float RiseSpeed = 16f;

    private readonly StalkerBoss stalker;
    private Phase phase;
    private float timer;
    private bool isRootEruption;
    private int wavesRemaining;
    private bool waveFromLeft;

    public StalkerCataclysmState(StalkerBoss stalker, BossStateMachine stateMachine) : base(stalker, stateMachine)
    {
        this.stalker = stalker;
    }

    public override void Enter()
    {
        stalker.ConsumeCataclysm();

        isRootEruption = stalker.CanUseRootEruption && (!stalker.CanUseEchoBarrage || Random.value < 0.5f);
        wavesRemaining = isRootEruption ? 1 : Mathf.Max(1, stalker.EchoWaveCount);
        waveFromLeft = Random.value < 0.5f;

        phase = Phase.Rise;
        timer = MaxRiseTime;
        stalker.SetPrototypeColor(Color.red);
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        switch (phase)
        {
            case Phase.Rise:
                BeginTelegraph();
                break;

            case Phase.Telegraph:
                phase = Phase.Attack;
                stalker.SetPrototypeColor(Color.white);
                ReleaseWave();
                break;

            case Phase.Attack:
                if (wavesRemaining > 0)
                {
                    ReleaseWave();
                }
                else
                {
                    phase = Phase.Recover;
                    timer = stalker.CataclysmRecoveryTime;
                    stalker.RestoreDefaultColor();
                }
                break;

            case Phase.Recover:
                stateMachine.ChangeState(stalker.ProwlState);
                break;
        }
    }

    public override void FixedTick()
    {
        if (phase != Phase.Rise) return;

        Vector2 topOfArena = new Vector2(stalker.Arena.center.x, stalker.Arena.min.y + stalker.Arena.size.y * 0.7f);
        if (stalker.MoveTowards(topOfArena, RiseSpeed))
        {
            BeginTelegraph();
        }
    }

    public override void Exit()
    {
        stalker.StartCataclysmCooldown();
        stalker.RestoreDefaultColor();
    }

    private void BeginTelegraph()
    {
        phase = Phase.Telegraph;
        timer = stalker.CataclysmTelegraphTime;
        stalker.SetPrototypeColor(new Color(1f, 0.4f, 0.1f));
        stalker.ShakeCamera();
    }

    private void ReleaseWave()
    {
        wavesRemaining--;

        if (isRootEruption)
        {
            stalker.SpawnRootEruption();
            timer = stalker.CataclysmRootDuration;
        }
        else
        {
            stalker.SpawnEchoWave(waveFromLeft);
            waveFromLeft = !waveFromLeft;
            timer = stalker.TimeBetweenEchoWaves;
        }
    }
}
