using System.Collections.Generic;
using UnityEngine;

public class TreesManager : MonoBehaviour
{
  static public List<TreeSpawnGroup> treeSpawnGroups;
  public SelectionPanelController selectionPanelController;
  public List<TreeSpawnGroup> groups;

  void Awake()
  {
    treeSpawnGroups = new List<TreeSpawnGroup>(groups);
  }
  public void AwakeTree()
  {
    TreeEntity tree = selectionPanelController.GetCurrentSelectedTree();
    if (tree.IsActive) return;

    LifeEnergyController.IncreaseEnergy(tree.awakeAddEnergy);
    tree.SetTreeStatus(true);
    selectionPanelController.Hide();
  }

  static public TreeEntity FindClosestActiveTree(Vector3 position)
  {
    float test = float.MaxValue;
    TreeEntity closestTree = null;
    foreach (TreeSpawnGroup group in treeSpawnGroups)
    {
      TreeEntity tree = group.GetTree();
      if (tree.IsActive)
      {
        Vector3 dir = position - tree.transform.position;
        dir.y = 0f;
        if (dir.magnitude < test)
        {
          test = dir.magnitude;
          closestTree = tree;
        }
      }
    }
    return closestTree;
  }

}