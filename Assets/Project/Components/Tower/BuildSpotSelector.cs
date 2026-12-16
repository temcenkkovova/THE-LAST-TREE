using UnityEngine;
using UnityEngine.EventSystems;

public class BuildSpotSelector : MonoBehaviour
{
  public LayerMask validateLayer;
  private Camera gameplayCamera;
  public BuildController buildController;


  // validates click 


  void OnEnable()
  {
    gameplayCamera = Camera.main;
    InputsController.OnLeftMousePressed += ValidateClick;
  }

  private void ValidateClick(Vector2 mousePos)
  {

    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

    Ray ray = gameplayCamera.ScreenPointToRay(mousePos);

    if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, validateLayer)) return;
    TowerBuildSpot spot = hit.collider.GetComponentInParent<TowerBuildSpot>();

    if (spot != null)
      buildController.TryBuild(spot);

  }

  void OnDisable()
  {
    InputsController.OnLeftMousePressed -= ValidateClick;
  }
}