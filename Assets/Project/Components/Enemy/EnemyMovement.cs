

using System;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour, ISlowable
{
  private EnemyTarget enemyTarget;
  private bool isMoving = false;
  public event Action<bool> OnMovementStateChanged;
  public float MoveSpeed { get; private set; } = 0;
  private float SlowMoveSpeed = 0;
  public float Radius { get; private set; } = 0;
  private bool HasSlow = false;

  public bool IsInAttackRadius = false;
  void Start()
  {
    enemyTarget = GetComponent<EnemyTarget>();
  }

  public void Init(float moveSpeed, float radius)
  {
    MoveSpeed = moveSpeed;
    Radius = radius;
  }
  void Update()
  {
    if (enemyTarget == null) return;
    MoveToTarget();
  }
  public void SetSlow(float slowPercentage)
  {
    if (HasSlow) return;


    SlowMoveSpeed = MoveSpeed * slowPercentage;

    HasSlow = true;
  }

  public void RemoveSlow()
  {

    SlowMoveSpeed = 0;
    HasSlow = false;

  }
  public void MoveToTarget()
  {

    if (enemyTarget.GetTarget() == null)
    {
      SetMovementState(false);
      return;
    }
    if (MoveSpeed == 0 || Radius == 0) return;
    Vector3 target = enemyTarget.GetTarget().transform.position;


    Vector3 delta = target - transform.position;
    delta.y = 0f;
    if (delta.sqrMagnitude <= Radius * Radius)
    {
      IsInAttackRadius = true;
      SetMovementState(false);
      return;
    }
    Vector3 dir = delta.normalized;
    if (dir.sqrMagnitude < 0.01)
    {
      IsInAttackRadius = true;
      SetMovementState(false);
      return;
    }
    float currentSpeed = HasSlow ? SlowMoveSpeed : MoveSpeed;
    transform.position = Vector3.MoveTowards(transform.position, target, currentSpeed * Time.deltaTime);
    IsInAttackRadius = false;
    transform.rotation = Quaternion.LookRotation(delta);
    SetMovementState(true);



  }
  private void SetMovementState(bool state)
  {
    if (isMoving == state) return;

    isMoving = state;
    OnMovementStateChanged?.Invoke(isMoving);
  }
}