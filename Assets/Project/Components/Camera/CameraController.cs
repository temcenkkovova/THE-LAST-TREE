using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{

  public Transform cameraRig;
  private float moveSpeed = 0.05f;
  public CinemachineCamera cinemachine;
  private float minOrthographicSize;
  private float maxOrthographicSize = 25f;
  private Vector2 MaxCameraPosition = new Vector2(20, 20);
  private Vector2 MinCameraPosition = new Vector2(-20f, -20f);
  private float zoomSpeed = 5f;
  void OnEnable()
  {
    InputsController.OnMouseDragging += MoveCamera;
  }

  void Start()
  {
    minOrthographicSize = cinemachine.Lens.OrthographicSize;
  }

  void OnDisable()
  {
    InputsController.OnMouseDragging -= MoveCamera;
  }

  void Update()
  {
    ChangeCameraSize(InputsController.CameraZoom);
  }
  public void MoveCamera(Vector2 delta)
  {
    Vector3 vector = new Vector3(-delta.x, 0f, -delta.y);

    cameraRig.position += vector * moveSpeed;
  }
  public void ResetCameraSize()
  {
    cinemachine.Lens.OrthographicSize = minOrthographicSize;
  }
  public void ChangeCameraSize(float scrollValue)
  {
    if (scrollValue == 0) return;

    float size = cinemachine.Lens.OrthographicSize;
    size -= Mathf.Sign(scrollValue) * zoomSpeed; // Sign - return scroll direction . Clamp - не позволяет камере выйти за пределы

    cinemachine.Lens.OrthographicSize = Mathf.Clamp(
          size,
          minOrthographicSize,
          maxOrthographicSize
      );

  }
}