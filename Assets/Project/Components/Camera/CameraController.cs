using UnityEngine;

public class CameraController : MonoBehaviour
{

  public Transform cameraRig;
  private float moveSpeed = 0.05f;
  void OnEnable()
  {
    InputsController.OnMouseDragging += MoveCamera;
  }

  void OnDisable()
  {
    InputsController.OnMouseDragging -= MoveCamera;
  }

  public void MoveCamera(Vector2 delta)
  {
    Vector3 vector = new Vector3(-delta.x, 0f, -delta.y);

    cameraRig.position += vector * moveSpeed;
  }

}