using System;
using UnityEngine;


public class ShowedDataInfo
{
  public string title;
  public int level;
  public bool isActive;
  public float awakenCost;
  public float currentEnergy;


  public ShowedDataInfo(string title = null, int level = 0, bool isActive = false, float awakenCost = 0, float currentEnergy = 0)
  {
    this.title = title;
    this.level = level;
    this.isActive = isActive;
    this.awakenCost = awakenCost;
    this.currentEnergy = currentEnergy;

  }
}
public class SelectionPanelController : MonoBehaviour
{

  public event Action<ShowedDataInfo> OnShowPanel;
  public event Action OnHidePanel;
  private TreeEntity currentTreeSelected;


  public void Show(ISelectable selectable)
  {
    ShowedDataInfo data = new ShowedDataInfo();
    switch (selectable)
    {
      case TreeEntity:
        TreeEntity tree = selectable as TreeEntity;
        currentTreeSelected = tree;
        TreeHealth treeHealth = tree.GetComponent<TreeHealth>();

        data = new ShowedDataInfo(tree.name, tree.Level, tree.IsActive, tree.awakeAddEnergy, treeHealth.CurrentHealth);


        OnShowPanel?.Invoke(data);
        break;
      case TowerEntity:
        TowerEntity tower = selectable as TowerEntity;


        break;
      default: break;
    }
    //OnShowPanel?.Invoke(data);

  }


  public void Hide()
  {
    currentTreeSelected = null;
    OnHidePanel?.Invoke();
  }

  public TreeEntity GetCurrentSelectedTree()
  {
    return currentTreeSelected;
  }
}