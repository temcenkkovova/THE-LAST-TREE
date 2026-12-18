using UnityEngine;
using UnityEngine.EventSystems;

public class BuildSpotSelector : MonoBehaviour
{
  public LayerMask buildSpotLayer;
  public LayerMask selectableLayer;
  private Camera gameplayCamera;
  public BuildController buildController;
  public SelectionPanelController selectionPanelController;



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
    int clickMask = buildSpotLayer.value | selectableLayer.value;

    if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, clickMask))
      return;

    int hitLayerMask = 1 << hit.collider.gameObject.layer;
    if ((buildSpotLayer.value & hitLayerMask) != 0)
    {
      TowerBuildSpot spot = hit.collider.GetComponentInParent<TowerBuildSpot>();

      if (spot != null)
        buildController.TryBuild(spot);

      return;
    }
    ISelectable selectable = hit.collider.GetComponentInParent<ISelectable>();

    if (selectable != null)
      selectionPanelController.Show(selectable);




  }

  void OnDisable()
  {
    InputsController.OnLeftMousePressed -= ValidateClick;
  }
}