using System;
using UnityEngine;

public class RockProjectile : MonoBehaviour, IProjectileStrategy
{
  private int projectileDamage;
  public event Action OnFinish;
  public void InitProjectileDamage(int projectileDamage)
  {
    this.projectileDamage = projectileDamage;
  }
  public void HitStrategy(Transform targetTr, int damage)
  {
    projectileDamage = damage;
    if (targetTr.TryGetComponent(out IDamageable damageable))
    {
      damageable.TakeDamage(projectileDamage);
      OnFinish?.Invoke();
    }
  }

}