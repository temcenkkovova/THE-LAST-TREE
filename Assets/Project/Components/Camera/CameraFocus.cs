using DG.Tweening;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class CameraFocus : MonoBehaviour
{

  public CinemachineCamera cinemachine;
  public CameraTargetFocusManager cameraTargetFocusManager;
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
    Transform targetTr = CameraTargetFocusManager.treeEntityFocused.transform;

    Vector3 forward = cameraRig.forward;

    float height = cameraRig.position.y - targetTr.position.y;
    float distance = height / -forward.y;

    Vector3 targetPosition = targetTr.position - forward * distance;
    cameraRig.DOKill();


    cameraRig.transform.DOMove(targetPosition, 0.4f).SetEase(Ease.OutCubic);

  }

}