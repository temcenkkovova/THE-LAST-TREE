using System.Collections.Generic;
using UnityEngine;

public class TowerAttack : Attack
{

  private TowerTargetSystem towerTargetSystem;

  public Projectile projectilePrefab;
  public Transform projectileStartPoint;
  private int startProjectileNumbers = 10;
  private List<Projectile> createdProjectiles = new List<Projectile>();
  void Awake()
  {
    towerTargetSystem = GetComponent<TowerTargetSystem>();
  }

  void Start()
  {
    CreateProjectiles();
  }

  public override void Update()
  {
    base.Update();
    if (towerTargetSystem.CurrentTarget == null) return;
    if (attackTimer <= 0)
    {
      IsAttacking = false;
    }
    TryAttack();
  }


  public override void ExecuteAttack()
  {
    base.ExecuteAttack();

  }

  public void TryAttack()
  {
    if (attackTimer > 0)
    {
      Debug.Log("Cooldown attack");
      return;
    }
    if (IsAttacking)
    {
      Debug.Log("Wait before attacking");
      return;
    }


    Shoot(towerTargetSystem.CurrentTarget.transform);
    ExecuteAttack();
  }
  public void Shoot(Transform trTransform)
  {
    foreach (Projectile pr in createdProjectiles)
    {
      if (pr.IsActive) continue;
      pr.ActivateProjectile(trTransform, projectileStartPoint.position, attackDamage);
      break;


    }
  }

  public void CreateProjectiles()
  {
    for (int i = 0; i < startProjectileNumbers; i++)
    {
      Projectile projectile = Instantiate(projectilePrefab, projectileStartPoint);
      projectile.DeactivateProjectile();
      createdProjectiles.Add(projectile);
    }
  }



}