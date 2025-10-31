public abstract class State<T>
{
    protected T owner;
    protected StateMachine<T> stateMachine;

    protected State(T owner, StateMachine<T> stateMachine)
    {
        this.owner = owner;
        this.stateMachine = stateMachine;
    }

    public abstract void Enter();
    public abstract void Tick(float deltaTime);
    public abstract void Exit();
}
