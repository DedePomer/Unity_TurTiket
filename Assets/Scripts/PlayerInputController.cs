using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    private InputSystem_Actions _inputActions;

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        _inputActions.Enable();
    }
    private void OnDisable()
    {
        _inputActions.Disable();
    }


    public Vector2 GetHorizantalMovement()
    {
        Vector2 inputVector = _inputActions.Player.Move.ReadValue<Vector2>();
        return inputVector;
    }
}
