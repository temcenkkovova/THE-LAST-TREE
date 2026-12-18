using System;
using UnityEngine;


public class ShowedDataInfo
{
  public string title;
  public int level;
  public bool isActive;

  public ShowedDataInfo(string title = null, int level = 0, bool isActive = false)
  {
    this.title = title;
    this.level = level;
    this.isActive = isActive;
  }
}
public class SelectionPanelController : MonoBehaviour
{

  public event Action<ShowedDataInfo> OnShowPanel;


  public void Show(ISelectable selectable)
  {
    ShowedDataInfo data = new ShowedDataInfo();
    switch (selectable)
    {
      case TreeEntity:
        TreeEntity tree = selectable as TreeEntity;
        if (tree.IsActive)
        {
          data = new ShowedDataInfo(tree.name, tree.Level, tree.IsActive);
        }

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

  }
}