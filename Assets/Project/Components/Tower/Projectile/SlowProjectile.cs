using System;
using UnityEngine;

public class SlowProjectile : MonoBehaviour, IProjectileStrategy
{
  private int projectileDamage = 30;
  private float slowPercentage = 0.75f;
  private int slowTime = 2;
  public event Action OnFinish;
  public void InitProjectileDamage(int projectileDamage, float slowPercentage)
  {
    this.projectileDamage = projectileDamage;
    this.slowPercentage = slowPercentage;
  }
  public void HitStrategy(Transform targetTr, int damage)
  {
    projectileDamage = damage;
    if (targetTr.TryGetComponent(out IDamageable damageable))
    {
      damageable.TakeDamage(projectileDamage);
    }
    if (targetTr.TryGetComponent(out ISlowable slowable))
    {
      slowable.ApplySlow(slowPercentage, slowTime);
    }

    OnFinish?.Invoke();
  }

}