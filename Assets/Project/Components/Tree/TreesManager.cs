using System.Collections.Generic;
using UnityEngine;

public class TreesManager : MonoBehaviour
{
  public List<TreeSpawnGroup> treeSpawnGroups;
  public SelectionPanelController selectionPanelController;



  public void AwakeTree()
  {
    TreeEntity tree = selectionPanelController.GetCurrentSelectedTree();
    if (tree.IsActive) return;

    LifeEnergyController.IncreaseEnergy(tree.awakeAddEnergy);
    tree.SetTreeStatus(true);
    selectionPanelController.Hide();
  }

}