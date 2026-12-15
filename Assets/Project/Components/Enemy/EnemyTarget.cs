using System;
using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
  private TreeEntity treeTarget;
  public TreeEntity temporaryField;
  void Start()
  {
    SetTarget(temporaryField);
  }
  public void SetTarget(TreeEntity target)
  {

    if (treeTarget != target)
      treeTarget = target;
  }

  public TreeEntity GetTarget()
  {
    return treeTarget;
  }
}