using System;
using UnityEngine;

public abstract class Attack : MonoBehaviour
{
  private float attackSpeed;
  private int attackDamage;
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
  public virtual void Init(float speed, int damage, float radius)
  {
    attackSpeed = speed;
    attackDamage = damage;
    attackRadius = radius;
  }
  protected virtual void FinishAttackAction()
  {
    IsAttacking = false;

  }


  public virtual void ExecuteAttack()
  {

    OnAttacking?.Invoke();
    IsAttacking = true;
    attackTimer = attackSpeed;

  }
}