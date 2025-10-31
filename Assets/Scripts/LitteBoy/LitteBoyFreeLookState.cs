using UnityEngine;

public class LitteBoyFreeLookState : State<LitteBoyController>
{
    public LitteBoyFreeLookState(LitteBoyController owner, StateMachine<LitteBoyController> stateMachine)
        : base(owner, stateMachine) { }

    public override void Enter()
    {
    }

    public override void Tick(float deltaTime)
    {
        HandleMovement(deltaTime);
    }

    public override void Exit()
    {
    }

    private void HandleMovement(float deltaTime)
    {
        Vector2 input = owner.InputHandler.MoveInput;
        if (input.sqrMagnitude < 0.01f)
        {
            StartIdleAnimation();
            return;
        }

        Vector3 moveDirection = CalculateMoveDirection(input);
        owner.LookTowards(moveDirection);
        owner.Move(moveDirection * owner.moveSpeed);
        StartRunningAnimation();
    }

    private Vector3 CalculateMoveDirection(Vector2 input)
    {
        Vector3 cameraForward = owner.mainCamera.transform.forward;
        Vector3 cameraRight = owner.mainCamera.transform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;
        Vector3 moveDirection = (cameraForward * input.y + cameraRight * input.x).normalized;
        return moveDirection;
    }

    private void StartRunningAnimation()
    {
        owner.Animator.SetFloat("Running", 1);
    }
    
    private void StartIdleAnimation()
    {
        owner.Animator.SetFloat("Running", 0);
    }
}
