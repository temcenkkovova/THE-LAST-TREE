using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InputsController : MonoBehaviour
{

  static public event Action<Vector2> OnLeftMousePressed;
  static public event Action<Vector2> OnMouseDragging;
  static public event Action OnFocusButtonPressed;
  private InputSystem_Actions inputActions;
  public Vector2 mousePosition;
  private float dragThreshold = 5f;

  private bool isLeftMousePressed = false;
  private bool isDragging = false;
  private Vector2 startMousePosition;

  void Update()
  {
    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
    if (!isLeftMousePressed) return;

    mousePosition = inputActions.UI.Point.ReadValue<Vector2>();
    if (!isDragging)
    {
      float distanceSqr = (startMousePosition - mousePosition).sqrMagnitude;
      if (distanceSqr >= dragThreshold * dragThreshold)
      {
        isDragging = true;
      }
    }
    if (isDragging)
    {
      Vector2 mousePositionDelta = inputActions.UI.PointDelta.ReadValue<Vector2>();

      OnMouseDragging?.Invoke(mousePositionDelta);
    }
  }
  void Awake()
  {
    inputActions = new InputSystem_Actions();
  }


  void OnEnable()
  {
    inputActions.UI.Click.performed += OnPress;
    inputActions.UI.Click.canceled += OnRelease;
    inputActions.Player.Focus.performed += OnFocus;

    inputActions.Enable();

  }
  void OnDisable()
  {
    inputActions.UI.Click.performed -= OnPress;
    inputActions.UI.Click.canceled -= OnRelease;
    inputActions.Player.Focus.performed -= OnFocus;
    inputActions.Disable();

  }
  public void OnFocus(InputAction.CallbackContext context)
  {
    OnFocusButtonPressed?.Invoke();
  }
  public void OnPress(InputAction.CallbackContext context)
  {
    isLeftMousePressed = true;
    isDragging = false;
    startMousePosition = inputActions.UI.Point.ReadValue<Vector2>();


  }
  public void OnRelease(InputAction.CallbackContext context)
  {

    if (isLeftMousePressed && !isDragging)
    {
      Vector2 mousePos = inputActions.UI.Point.ReadValue<Vector2>();
      OnLeftMousePressed?.Invoke(mousePos);


    }
    isLeftMousePressed = false;
    isDragging = false;

  }


}