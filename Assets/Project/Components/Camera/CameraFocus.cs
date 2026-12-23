using DG.Tweening;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class CameraFocus : MonoBehaviour
{

  public CinemachineCamera cinemachine;
  public CameraTargetFocusManager cameraTargetFocusManager;
  public CameraController cameraController;
  public Transform cameraRig;

  void OnEnable()
  {
    InputsController.OnFocusButtonPressed += FocusOnObject;
  }

  void OnDisable()
  {
    InputsController.OnFocusButtonPressed -= FocusOnObject;
  }

  public void FocusOnObject()
  {
    if (CameraTargetFocusManager.treeEntityFocused == null) return;
    Transform targetTr =
        CameraTargetFocusManager.treeEntityFocused.transform;

    Vector3 targetPosition = new Vector3(
        targetTr.position.x,
        cameraRig.position.y,
        targetTr.position.z
    );

    cameraRig.DOKill();

    cameraRig.DOMove(targetPosition, 0.4f)
        .SetEase(Ease.OutCubic);
    cameraController.ResetCameraSize();
  }

}