using System;
using UnityEngine;

public abstract class Attack : MonoBehaviour
{
  private float attackSpeed;
  public int attackDamage { get; private set; }
  private float attackRadius;
  public float attackTimer;

  public bool IsAttacking = false;
  public ProjectileCollider projectileCollider;

  public event Action OnAttacking;

  public virtual void Update()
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


    IsAttacking = true;
    attackTimer = attackSpeed;
    OnAttacking?.Invoke();
  }
}