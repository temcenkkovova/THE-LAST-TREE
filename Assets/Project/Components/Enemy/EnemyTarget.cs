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
    if (treeTarget != null)
    {
      treeTarget.GetComponent<TreeHealth>().OnDead -= ChangeTarget;
    }


    // if (treeTarget != target)
    treeTarget = target;
    if (treeTarget != null)
      treeTarget.GetComponent<TreeHealth>().OnDead += ChangeTarget;
  }
  void OnDisable()
  {
    if (treeTarget != null)
    {
      treeTarget.GetComponent<TreeHealth>().OnDead -= ChangeTarget;
    }
  }
  public void ChangeTarget()
  {
    SetTarget(TreesManager.FindClosestActiveTree(transform.position));
  }
  public TreeEntity GetTarget()
  {
    return treeTarget;
  }
}