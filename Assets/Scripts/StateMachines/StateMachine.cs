public class StateMachine<T>
{
    public State<T> CurrentState { get; private set; }

    public void SwitchState(State<T> newState)
    {
        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState?.Enter();
    }

    public void Tick(float deltaTime)
    {
        CurrentState?.Tick(deltaTime);
    }
}
