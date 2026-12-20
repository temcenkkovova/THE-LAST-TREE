using System.Collections.Generic;
using UnityEngine;

public class TreesManager : MonoBehaviour
{
  static public List<TreeSpawnGroup> treeSpawnGroups;
  public SelectionPanelController selectionPanelController;
  public List<TreeSpawnGroup> groups;

  private int healTreeCost = 20;

  void Awake()
  {
    treeSpawnGroups = new List<TreeSpawnGroup>(groups);
  }
  public void AwakeTree()
  {
    TreeEntity tree = selectionPanelController.GetCurrentSelectedTree();
    if (tree.IsActive) return;
    if (!LifeEnergyController.IsEnoughEnergy(tree.awakeAddEnergy)) return;

    LifeEnergyController.ReduceEnergy(tree.awakeAddEnergy);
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

  public void RealizedTreeHeal()
  {
    if (!LifeEnergyController.IsEnoughEnergy(healTreeCost)) return;
    TreeEntity tree = selectionPanelController.GetCurrentSelectedTree();
    TreeHealth treeHealth = tree.GetComponent<TreeHealth>();
    if (treeHealth.CurrentHealth == treeHealth.MaxHealth) return;


    LifeEnergyController.ReduceEnergy(healTreeCost);
    int healPercentage = (int)(treeHealth.CurrentHealth * 0.4f);

    treeHealth.Heal(healPercentage);

  }
}