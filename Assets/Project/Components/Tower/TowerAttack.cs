using UnityEngine;

public class TowerAttack : Attack
{

  private TowerTargetSystem towerTargetSystem;

  void Awake()
  {
    towerTargetSystem = GetComponent<TowerTargetSystem>();
  }

  void OnEnable()
  {
    if (towerTargetSystem != null)
      towerTargetSystem.OnTargetChanged += TryAttack;
  }

  public override void ExecuteAttack()
  {
    base.ExecuteAttack();

  }

  public void TryAttack(EnemyEntity targetEnemy)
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
    ExecuteAttack();
  }



  void OnDisable()
  {
    if (towerTargetSystem != null)
      towerTargetSystem.OnTargetChanged -= TryAttack;
  }
}