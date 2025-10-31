using UnityEngine;

public class PlayerFreeLookState : State<PlayerController>
{
    public PlayerFreeLookState(PlayerController owner, StateMachine<PlayerController> stateMachine)
    : base(owner, stateMachine) { }

    public override void Enter()
    {
        owner.InputHandler.AttackEvent += HandleAttack;
    }

    public override void Tick(float deltaTime)
    {
        HandleMovement(deltaTime);
    }

    public override void Exit()
    {
        owner.InputHandler.AttackEvent -= HandleAttack;
    }

    private void HandleMovement(float deltaTime)
    {
        Vector2 input = owner.InputHandler.MoveInput;
        if (input.sqrMagnitude < 0.01f)
        {
            StartIdleAnimation();
            return;
        }

        Vector3 camForward = owner.mainCamera.transform.forward;
        Vector3 camRight = owner.mainCamera.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        Vector3 moveDirection = (camForward * input.y + camRight * input.x).normalized;

        owner.LookTowards(moveDirection);
        owner.Move(moveDirection * owner.moveSpeed);
        StartRunningAnimation();
    }

    private void StartRunningAnimation()
    {
        owner.Animator.SetFloat("Running", 1);
    }

    private void StartIdleAnimation()
    {
        owner.Animator.SetFloat("Running", 0);
    }

    private void HandleAttack()
    {
        stateMachine.SwitchState(new PlayerAttackState(owner, stateMachine));
    }
}
