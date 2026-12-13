// Base of all boss states. FixedTick is meant for physics movement, Tick for timers and decisions.
public abstract class BossState
{
    protected BossBase boss;
    protected BossStateMachine stateMachine;

    public BossState(BossBase boss, BossStateMachine stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }

    public virtual void Enter() { }
    public virtual void Tick() { }
    public virtual void FixedTick() { }
    public virtual void Exit() { }
}