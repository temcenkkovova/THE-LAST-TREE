
using UnityEngine;
using UnityEngine.EventSystems;

public class BuildSpotSelector : MonoBehaviour
{
  public LayerMask buildSpotLayer;
  public LayerMask selectableLayer;
  private Camera gameplayCamera;
  public BuildController buildController;
  public SelectionPanelController selectionPanelController;
  public TowerEntity towerEntity { get; private set; }


  // validates click 

  public void HandleUpgradeTower()
  {

    if (!LifeEnergyController.IsEnoughEnergy(towerEntity.TowerData.UpdateCost)) return;
    LifeEnergyController.ReduceEnergy(towerEntity.TowerData.UpdateCost);
    towerEntity.UpgradeTower();
    selectionPanelController.Hide();

  }
  void OnEnable()
  {
    gameplayCamera = Camera.main;
    InputsController.OnLeftMousePressed += ValidateClick;
  }

  private void ValidateClick(Vector2 mousePos)
  {

    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
    selectionPanelController.Hide();
    towerEntity = null;
    CameraTargetFocusManager.ResetFocusTarget();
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

    if (selectable as TowerEntity)
    {
      towerEntity = hit.collider.GetComponent<TowerEntity>();

    }
    if (selectable as TreeEntity)
    {
      TreeEntity tree = hit.collider.GetComponent<TreeEntity>();
      CameraTargetFocusManager.SetNewTarget(tree);
    }


  }

  void OnDisable()
  {
    InputsController.OnLeftMousePressed -= ValidateClick;
  }
}