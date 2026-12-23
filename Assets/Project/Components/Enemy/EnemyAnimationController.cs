using System;
using UnityEngine;

public class EnemyAnimationController : MonoBehaviour
{
  private Animator animator;
  private EnemyMovement enemyMovement;
  private EnemyAttack enemyAttack;
  public event Action OnHitWindowOpened;
  public event Action OnHitWindowClosed;
  public event Action OnFinishAttackAnimation;

  void Awake()
  {
    animator = GetComponent<Animator>();
    enemyAttack = GetComponentInParent<EnemyAttack>();
    enemyMovement = GetComponentInParent<EnemyMovement>();
  }
  void Update()
  {

  }

  void OnEnable()
  {
    enemyMovement.OnMovementStateChanged += SetMoveAnimation;
    enemyAttack.OnAttacking += SetAttackAnimation;
  }
  void OnDisable()
  {
    enemyMovement.OnMovementStateChanged -= SetMoveAnimation;
    enemyAttack.OnAttacking -= SetAttackAnimation;
  }

  private void SetMoveAnimation(bool isMoving)
  {
    animator.SetFloat("Move", isMoving ? 1f : 0f);
  }
  private void SetAttackAnimation()
  {
    animator.SetTrigger("Attack");
  }
  public void HandleHitWindowOpened()
  {
    AudioManager.Instance.PlayEnemyAttack(0.05f);
    OnHitWindowOpened?.Invoke();

  }
  private void HandleHitWindowClosed()
  {
    OnHitWindowClosed?.Invoke();
  }
  public void HandleFinishAttackAnimation()
  {
    OnFinishAttackAnimation?.Invoke();

  }

}