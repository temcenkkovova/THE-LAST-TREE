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
  public override void Init(float speed, int damage, float radius)
  {
    base.Init(speed, damage, radius);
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
      TryAttack();
    }

  }


  private void TryAttack()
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


}