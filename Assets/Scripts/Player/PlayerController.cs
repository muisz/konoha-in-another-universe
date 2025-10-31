using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float rotationSpeed = 10f;
    public Camera mainCamera;

    private CharacterController controller;
    private StateMachine<PlayerController> stateMachine;
    public PlayerInputHandler InputHandler { get; private set; }
    public Animator Animator { get; private set; }
    public List<Attack> attacks;

    private Vector3 velocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        InputHandler = GetComponent<PlayerInputHandler>();
        stateMachine = new StateMachine<PlayerController>();
        Animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        stateMachine.SwitchState(new PlayerFreeLookState(this, stateMachine));
    }

    void Update()
    {
        stateMachine.Tick(Time.deltaTime);
        ApplyGravity();
    }

    public void Move(Vector3 motion)
    {
        controller.Move(motion * Time.deltaTime);
    }

    public void LookTowards(Vector3 direction)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += Physics.gravity.y * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
