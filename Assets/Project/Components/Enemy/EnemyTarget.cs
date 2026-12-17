using System;
using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
  public TreeEntity treeTarget;

  void Start()
  {

  }
  public void SetTarget(TreeEntity target)
  {

    // if (treeTarget != target)
    treeTarget = target;
  }

  public TreeEntity GetTarget()
  {
    return treeTarget;
  }
}