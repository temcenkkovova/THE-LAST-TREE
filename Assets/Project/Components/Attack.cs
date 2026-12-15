using System;
using UnityEngine;

public abstract class Attack : MonoBehaviour
{
  private float attackSpeed;
  private float attackDamage;
  private float attackRadius;
  public float attackTimer;

  public bool IsAttacking = false;
  public ProjectileCollider projectileCollider;

  public event Action OnAttacking;

  protected virtual void Update()
  {
    if (attackTimer > 0)

      attackTimer -= Time.deltaTime;



  }
  public void Init(float speed, float damage, float radius)
  {
    attackSpeed = speed;
    attackDamage = damage;
    attackRadius = radius;
  }
  protected virtual void FinishAttackAction()
  {
    IsAttacking = false;

  }


  protected virtual void ExecuteAttack()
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
    OnAttacking?.Invoke();
    IsAttacking = true;
    attackTimer = attackSpeed;

  }
}