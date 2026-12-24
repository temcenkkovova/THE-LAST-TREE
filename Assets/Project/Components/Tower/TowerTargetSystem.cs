using System;
using System.Collections.Generic;
using UnityEngine;

public class TowerTargetSystem : MonoBehaviour
{
  private float towerAttackRadius; // сюда записать реальный радиус атаки башни 
  private EnemyEntity currentTarget;
  public EnemyEntity CurrentTarget => IsValidTarget(currentTarget) ? currentTarget : null;
  private float checkTimer;
  public float checkInterval = 0.2f;
  public event Action<EnemyEntity> OnTargetChanged;
  private Tower towerData;

  private void OnDrawGizmosSelected()
  {
    Gizmos.color = Color.green;

    Gizmos.DrawWireSphere(
        transform.position,
        towerAttackRadius
    );
  }

  public void Init(Tower towerData)
  {
    this.towerData = towerData;
    float totalRadius = this.towerData.AttackRadius + 1f;
    towerAttackRadius = totalRadius;
  }
  void Update()
  {
    checkTimer += Time.deltaTime;
    if (checkTimer < checkInterval)
      return;

    checkTimer = 0;
    if (CurrentTarget == null)
      FindClosestEnemy();
  }
  public void FindClosestEnemy()
  {
    List<EnemyEntity> enemiesPool = EnemyEntity.enemies;
    EnemyEntity target = null;

    float radiusSqr = towerAttackRadius * towerAttackRadius;
    float closestDistanceSqr = float.PositiveInfinity;

    Vector3 towerPosition = transform.position;

    foreach (EnemyEntity enemy in enemiesPool)
    {

      if (enemy == null || !enemy.isActiveAndEnabled)
        continue;
      float distanceSqr = (enemy.transform.position - transform.position).sqrMagnitude;

      if (distanceSqr > radiusSqr || distanceSqr >= closestDistanceSqr)
        continue;

      closestDistanceSqr = distanceSqr;
      target = enemy;

    }
    if (target != currentTarget)
    {
      currentTarget = target;
      OnTargetChanged?.Invoke(currentTarget);
    }
  }

  private bool IsValidTarget(EnemyEntity enemy)
  {
    if (enemy == null || !enemy.isActiveAndEnabled)
      return false;

    float distanceSqr = (enemy.transform.position - transform.position).sqrMagnitude;

    return distanceSqr <= towerAttackRadius * towerAttackRadius;
  }
}