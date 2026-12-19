using System.Collections.Generic;
using UnityEngine;

public class TreesPanelUI : MonoBehaviour
{

  public Transform gridParent;
  public PanelItem itemPrefab;

  private List<PanelItem> items = new List<PanelItem>();

  void Start()
  {
    RebuildPanel(true);
    if (TreesManager.treeSpawnGroups == null) return;
    foreach (TreeSpawnGroup group in TreesManager.treeSpawnGroups)
    {

      group.GetTree().OnTreeStatusChanged += RebuildPanel;

    }
  }
  void OnEnable()
  {


  }

  void OnDisable()
  {
    if (TreesManager.treeSpawnGroups == null) return;
    foreach (TreeSpawnGroup group in TreesManager.treeSpawnGroups)
    {
      group.GetTree().OnTreeStatusChanged -= RebuildPanel;

    }
  }
  public void RebuildPanel(bool status)
  {
    foreach (PanelItem item in items)
    {
      item.OnClicked -= HandleSelectedIcon;
      Destroy(item.gameObject);

    }
    items.Clear();

    foreach (TreeSpawnGroup group in TreesManager.treeSpawnGroups)
    {
      if (group.GetTree().IsActive)
      {

        PanelItem panelItem = Instantiate(itemPrefab, gridParent);
        panelItem.Init(group.GetTree());
        items.Add(panelItem);

      }

    }
    foreach (PanelItem item in items)
    {
      item.OnClicked += HandleSelectedIcon;
    }

  }

  public void HandleSelectedIcon(PanelItem selectedItem)
  {
    if (items.Count <= 0) return;

    foreach (PanelItem item in items)
    {
      if (item == selectedItem)
      {
        item.SelectItem();

        TreeEntity treeEntity = item.GetTreeItem();
        CameraTargetFocusManager.SetNewTarget(treeEntity);
      }
      else
      {
        item.UnSelectItem();
      }
    }
  }
}