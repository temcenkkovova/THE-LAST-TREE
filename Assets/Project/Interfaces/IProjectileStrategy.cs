using System;
using UnityEngine;

public interface IProjectileStrategy
{
  void HitStrategy(Transform trTarget, int damage);
  event Action OnFinish;

}