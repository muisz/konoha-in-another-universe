using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ForceReceiver : MonoBehaviour
{
    private float verticalVelocity;
    public CharacterController controller;

    public Vector3 Movement => Vector3.up * verticalVelocity;

    public void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (verticalVelocity < 0f && controller.isGrounded)
            verticalVelocity = Physics.gravity.y * Time.deltaTime;
        else
            verticalVelocity += Physics.gravity.y * Time.deltaTime;
    }
}
