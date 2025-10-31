using UnityEngine;

public class PlayerAttackState : State<PlayerController>
{
    private float elapsedTime = 0f;
    private Attack currentAttack;
    private int nextAttackIndex = -1;

    public PlayerAttackState(PlayerController owner, StateMachine<PlayerController> stateMachine)
        : base(owner, stateMachine) { }

    public override void Enter()
    {
        if (owner.attacks.Count == 0)
            ToFreeLookState();
        else
            currentAttack = owner.attacks[0];

        owner.InputHandler.AttackEvent += OnAttack;
    }

    public override void Tick(float deltaTime)
    {
        elapsedTime += deltaTime;

        Debug.Log(currentAttack.animationName);
        owner.Animator.CrossFade(currentAttack.animationName, 0);

        if (elapsedTime > currentAttack.duration)
        {
            if (nextAttackIndex != -1)
            {
                currentAttack = owner.attacks[nextAttackIndex];
                elapsedTime = 0f;
                nextAttackIndex = -1;
            }
            else
                ToFreeLookState();
        }
    }

    public override void Exit()
    {
        Debug.Log("Exit");
        owner.InputHandler.AttackEvent -= OnAttack;
    }

    private void ToFreeLookState()
    {
        stateMachine.SwitchState(new PlayerFreeLookState(owner, stateMachine));
    }

    private int GetNextAttackIndex()
    {
        int index = owner.attacks.IndexOf(currentAttack);
        if (index < owner.attacks.Count - 1)
            return index + 1;
        return 0;
    }

    private void OnAttack()
    {
        nextAttackIndex = GetNextAttackIndex();
    }
}
