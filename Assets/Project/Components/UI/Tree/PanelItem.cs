using System;
using UnityEngine;

public class PanelItem : MonoBehaviour
{
  public bool isSelected = false;
  public GameObject selectedBorder;
  public event Action<PanelItem> OnClicked;

  private TreeEntity treeEntity;
  public void Init(TreeEntity treeEntity)
  {
    this.treeEntity = treeEntity;
    selectedBorder.SetActive(false);
  }

  public void SelectItem()
  {
    isSelected = true;
    selectedBorder.SetActive(true);
  }
  public void UnSelectItem()
  {
    isSelected = false;
    selectedBorder.SetActive(false);
  }

  public void HandleClickOnItem()
  {
    OnClicked?.Invoke(this);
  }

  public TreeEntity GetTreeItem()
  {
    return treeEntity;
  }
}