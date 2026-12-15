

using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
  private EnemyTarget enemyTarget;
  private bool isMoving = false;
  public float MoveSpeed { get; private set; } = 0;
  public float Radius { get; private set; } = 0;

  public bool IsInAttackRadius = false;
  void Awake()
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
  public void MoveToTarget()
  {

    if (enemyTarget.GetTarget() == null) return;
    if (MoveSpeed == 0 || Radius == 0) return;
    Vector3 target = enemyTarget.GetTarget().transform.position;


    Vector3 delta = target - transform.position;
    delta.y = 0f;
    if (delta.sqrMagnitude <= Radius * Radius)
    {
      IsInAttackRadius = true;
      isMoving = false;
      return;
    }
    Vector3 dir = delta.normalized;
    if (dir.sqrMagnitude < 0.01)
    {
      IsInAttackRadius = true;
      isMoving = false;
      return;
    }

    transform.position = Vector3.MoveTowards(transform.position, target, MoveSpeed * Time.deltaTime);
    IsInAttackRadius = false;
    transform.rotation = Quaternion.LookRotation(delta);
    isMoving = true;



  }
}