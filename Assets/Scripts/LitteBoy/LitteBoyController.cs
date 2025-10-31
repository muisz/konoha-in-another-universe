using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(LitteBoyInputHandler))]
public class LitteBoyController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float rotationSpeed = 10f;
    public Camera mainCamera;

    public LitteBoyInputHandler InputHandler { get; private set; }
    public Animator Animator { get; private set; }

    private CharacterController controller;
    private StateMachine<LitteBoyController> stateMachine;
    private Vector3 velocity;


    void Awake()
    {
        controller = GetComponent<CharacterController>();
        InputHandler = GetComponent<LitteBoyInputHandler>();
        stateMachine = new StateMachine<LitteBoyController>();
        Animator = GetComponent<Animator>();
    }

    void Start()
    {
        stateMachine.SwitchState(new LitteBoyFreeLookState(this, stateMachine));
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
