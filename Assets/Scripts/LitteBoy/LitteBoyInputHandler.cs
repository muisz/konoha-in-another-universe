using UnityEngine;
using UnityEngine.InputSystem;

public class LitteBoyInputHandler : MonoBehaviour, LitteBoyInputActions.IPlayerActions
{
    public Vector2 MoveInput { get; private set; }
    
    private LitteBoyInputActions inputActions;


    void Awake()
    {
        inputActions = new LitteBoyInputActions();
        inputActions.Player.SetCallbacks(this);
    }

    void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }
}
