using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public InputActionAsset inputActions;
    private Vector2 mouseInput;
    private InputAction mouseMovement;
    private InputAction mousePoint;
    private InputAction mouseSelection;
    public Vector2 mousePosition;
    public bool isSelecting;

    public bool SelectPressed() => mouseSelection.WasPressedThisFrame();

    void Awake()
    {
        mouseMovement = inputActions.FindAction("Look", true);
        mousePoint = inputActions.FindAction("Player/Point", true);
        mouseSelection = inputActions.FindAction("Player/Select", true);
    }
    private void OnEnable()
    {
        inputActions.Enable();

        mouseMovement.performed += OnLook;
        mouseMovement.canceled += OnLook;
        mousePoint.performed += OnPoint;
        mousePoint.canceled += OnPoint;
        mouseSelection.performed += OnSelect;
        mouseSelection.canceled += OnSelect;
    }    

    void OnDisable()
    {
        inputActions.Disable();

        mouseMovement.performed -= OnLook;
        mouseMovement.canceled -= OnLook;
        mousePoint.performed -= OnPoint;
        mousePoint.canceled -= OnPoint;
        mouseSelection.performed -= OnSelect;
        mouseSelection.canceled -= OnSelect;
    }
    void OnLook(InputAction.CallbackContext ctx)
    {
        mouseInput = ctx.ReadValue<Vector2>();

        //THESE DEBUGS WITH THE TIMESTEP SET TO 0.01 SHOULD NOT RUN AS THEY CAUSE STUTTERING
      //  Debug.Log("Mouse Input:" + mouseInput);
    }

    void OnPoint(InputAction.CallbackContext ctx)
    {
        mousePosition = ctx.ReadValue<Vector2>();
     //   Debug.Log("Mouse Position:" + mousePosition);
    }

    void OnSelect(InputAction.CallbackContext ctx)
    {
        mousePosition = mousePoint.ReadValue<Vector2>();
        isSelecting = ctx.ReadValueAsButton();
      //  Debug.Log("Mouse Selection:" + isSelecting);
    }
}
