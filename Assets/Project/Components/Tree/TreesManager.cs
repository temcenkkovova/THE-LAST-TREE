using System;
using System.Collections.Generic;
using UnityEngine;

public class TreesManager : MonoBehaviour
{
  static public List<TreeSpawnGroup> treeSpawnGroups;
  public SelectionPanelController selectionPanelController;
  public List<TreeSpawnGroup> groups;
  public event Action OnTreeAwake;
  public event Action OnDeadTree;

  private int healTreeCost = 20;

  void Awake()
  {
    treeSpawnGroups = new List<TreeSpawnGroup>(groups);
  }
  void Start()
  {
    SetQuestEvents();
  }
  public void AwakeTree()
  {
    TreeEntity tree = selectionPanelController.GetCurrentSelectedTree();
    TreeHealth treeHealth = tree.GetComponent<TreeHealth>();
    if (tree.IsActive) return;
    if (!LifeEnergyController.IsEnoughEnergy(tree.awakeAddEnergy)) return;

    LifeEnergyController.ReduceEnergy(tree.awakeAddEnergy);
    LifeEnergyController.AddEnergyIncome(tree.incomeEnergy);
    tree.SetTreeStatus(true);

    selectionPanelController.Hide();
    AudioManager.Instance.PlayAwaken(0.2f);
    OnTreeAwake?.Invoke();
  }
  public void SetQuestEvents()
  {

    foreach (TreeSpawnGroup group in treeSpawnGroups)
    {
      TreeHealth treeHealth = group.GetTree().GetComponent<TreeHealth>();
      treeHealth.OnDormant += DormantTree;
    }
  }
  public void DormantTree(TreeHealth treeHealth)
  {
    treeHealth.OnDormant -= DormantTree;
    OnDeadTree?.Invoke();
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
    int healPercentage = (int)(treeHealth.MaxHealth * 0.3f);

    treeHealth.Heal(healPercentage);
    AudioManager.Instance.PlayHeal(0.5f);

  }
}