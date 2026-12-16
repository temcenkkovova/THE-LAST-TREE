using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputsController : MonoBehaviour
{

  static public event Action<Vector2> OnLeftMousePressed;
  private InputSystem_Actions inputActions;

  void Awake()
  {
    inputActions = new InputSystem_Actions();
  }
  void OnEnable()
  {
    inputActions.UI.Click.performed += LeftMousePressed;
    inputActions.Enable();

  }
  void OnDisable()
  {
    inputActions.UI.Click.performed -= LeftMousePressed;
    inputActions.Disable();

  }


  public void LeftMousePressed(InputAction.CallbackContext context)
  {
    Debug.Log("qas");
    Vector2 mousePos = Mouse.current.position.ReadValue();

    OnLeftMousePressed?.Invoke(mousePos);


  }
}