using System;
using UnityEngine;

public class CameraTargetFocusManager : MonoBehaviour
{

  static public TreeEntity treeEntityFocused;
  static public event Action<TreeEntity> OnNewFocusTarget;

  static public void SetNewTarget(TreeEntity tree)
  {
    treeEntityFocused = tree;
    OnNewFocusTarget?.Invoke(treeEntityFocused);
  }

  static public void ResetFocusTarget()
  {
    treeEntityFocused = null;
    OnNewFocusTarget?.Invoke(treeEntityFocused);
  }
}