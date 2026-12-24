using System.Collections.Generic;
using UnityEngine;

public class TowerAttack : Attack
{
  private TowerTargetSystem towerTargetSystem;
  public Transform projectileStartPoint;
  private TowerAnimationsController towerAnimationsController;
  private Tower towerData;
  private IAttackStrategy attackStrategy;
  void Awake()
  {
    towerTargetSystem = GetComponent<TowerTargetSystem>();
    towerAnimationsController = GetComponentInChildren<TowerAnimationsController>();
    attackStrategy = GetComponent<IAttackStrategy>();
  }
  public void InitAttackData(Tower towerData)
  {
    if (this.towerData != null)
      this.towerData.OnDataChanged -= ChangeAttackData;

    this.towerData = towerData;
    this.towerData.OnDataChanged += ChangeAttackData;
    Init(towerData.AttackInterval, towerData.AttackDamage, towerData.AttackRadius);
  }
  public void ChangeAttackData()
  {
    Init(towerData.AttackInterval, towerData.AttackDamage, towerData.AttackRadius);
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
    ExecuteAttack();
  }
  public void RealizeAttack()
  {
    if (towerTargetSystem.CurrentTarget == null || attackStrategy == null) return;
    Transform trTransform = towerTargetSystem.CurrentTarget.transform;
    attackStrategy.StartStrategy(towerData.AttackDamage, towerData.AttackRadius, trTransform, projectileStartPoint);
  }

  void OnDisable()
  {
    if (towerAnimationsController != null)
      towerAnimationsController.OnShootAnimationPosition -= RealizeAttack;
    if (towerData != null)
      towerData.OnDataChanged -= ChangeAttackData;
  }
  void OnEnable()
  {
    if (towerAnimationsController != null)
      towerAnimationsController.OnShootAnimationPosition += RealizeAttack;
  }

}