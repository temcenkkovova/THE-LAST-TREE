using System;
using System.Collections.Generic;
using UnityEngine;

public class TowerTargetSystem : MonoBehaviour
{
  private float radiusSqr;
  private EnemyEntity currentTarget;
  private float checkTimer;
  public float checkInterval = 0.5f;
  public event Action<EnemyEntity> OnTargetChanged;

  void Update()
  {
    checkTimer += Time.deltaTime;
    if (checkTimer >= checkInterval)
    {
      checkTimer = 0;
      if (currentTarget == null || (currentTarget.transform.position - transform.position).sqrMagnitude > radiusSqr)
      {
        FindClosestEnemy();
      }

    }
  }
  public void FindClosestEnemy()
  {
    List<EnemyEntity> activeEnemies = EnemyEntity.enemies;
    EnemyEntity target = null;
    float closestDistance = float.MaxValue;

    foreach (EnemyEntity enemy in activeEnemies)
    {
      float dist = (enemy.transform.position - transform.position).sqrMagnitude;

      if (dist < radiusSqr && dist < closestDistance)
      {
        closestDistance = dist;
        target = enemy;
      }
    }
    if (target != currentTarget)
    {
      currentTarget = target;
      OnTargetChanged?.Invoke(currentTarget);
    }
  }
}