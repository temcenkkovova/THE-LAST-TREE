using UnityEngine;

public class EnemyAttack : Attack
{

  private EnemyMovement enemyMovement;
  private EnemyAnimations enemyAnimations;



  void Awake()
  {
    enemyMovement = GetComponent<EnemyMovement>();
    enemyAnimations = GetComponent<EnemyAnimations>();
  }


  void OnDisable()
  {
    if (enemyAnimations == null) return;
    enemyAnimations.OnFinishAttackAnimation -= projectileCollider.DeactivateCollider;
    enemyAnimations.OnHitWindowOpened -= projectileCollider.ActivateCollider;
    enemyAnimations.OnHitWindowClosed -= projectileCollider.DeactivateCollider;
  }
  void OnEnable()
  {

    if (enemyAnimations == null) return;
    enemyAnimations.OnHitWindowClosed += projectileCollider.DeactivateCollider;
    enemyAnimations.OnHitWindowOpened += projectileCollider.ActivateCollider;
    enemyAnimations.OnFinishAttackAnimation += FinishAttackAction;
  }

  protected override void FinishAttackAction()
  {
    base.FinishAttackAction();
  }


  protected override void Update()
  {
    base.Update();
    if (enemyMovement == null) return;

    if (enemyMovement.IsInAttackRadius && !IsAttacking)
    {
      ExecuteAttack();
    }

  }
  protected override void ExecuteAttack()
  {


    base.ExecuteAttack();

  }
}