using System.Collections.Generic;
using UnityEngine;

public class TowerAttack : Attack
{

  private TowerTargetSystem towerTargetSystem;

  public Projectile projectilePrefab;
  public Transform projectileStartPoint;
  private int startProjectileNumbers = 10;
  private List<Projectile> createdProjectiles = new List<Projectile>();
  private TowerAnimationsController towerAnimationsController;
  private Tower towerData;
  void Awake()
  {
    towerTargetSystem = GetComponent<TowerTargetSystem>();
    towerAnimationsController = GetComponentInChildren<TowerAnimationsController>();
  }
  public void InitAttackData(Tower towerData)
  {
    this.towerData = towerData;
    this.towerData.OnDataChanged += ChangeAttackData;
    Init(towerData.AttackInterval, towerData.AttackDamage, towerData.AttackRadius);
  }


  public void ChangeAttackData()
  {
    Init(towerData.AttackInterval, towerData.AttackDamage, towerData.AttackRadius);
  }
  void Start()
  {
    CreateProjectiles();
  }

  void OnDisable()
  {
    if (towerAnimationsController != null)
      towerAnimationsController.OnShootAnimationPosition -= Shoot;
    if (towerData != null)
      towerData.OnDataChanged -= ChangeAttackData;
  }
  void OnEnable()
  {
    if (towerAnimationsController != null)
      towerAnimationsController.OnShootAnimationPosition += Shoot;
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
    if (towerTargetSystem.CurrentTarget == null) return;
    towerAnimationsController.PlayAttackAnimation();
    // Shoot(towerTargetSystem.CurrentTarget.transform);
    ExecuteAttack();
  }
  public void Shoot()
  {
    if (towerTargetSystem.CurrentTarget == null) return;
    Transform trTransform = towerTargetSystem.CurrentTarget.transform;
    foreach (Projectile pr in createdProjectiles)
    {
      if (pr.IsActive) continue;
      AudioManager.Instance.PlayTowerShoot(0.05f);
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