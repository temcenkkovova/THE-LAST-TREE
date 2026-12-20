using UnityEngine;

public class TowerRotation : MonoBehaviour
{
  private TowerTargetSystem towerTargetSystem;
  public Transform towerVisual;


  void Awake()
  {
    towerTargetSystem = GetComponent<TowerTargetSystem>();
  }



  void Update()
  {
    if (towerTargetSystem.CurrentTarget == null) return;

    RotateTower(towerTargetSystem.CurrentTarget);
  }
  public void RotateTower(EnemyEntity enemyEntity)
  {
    Vector3 rotateDir = enemyEntity.transform.position - towerVisual.position;
    rotateDir.y = 0f;
    if (rotateDir.sqrMagnitude < 0.000001f) return;
    Quaternion rotateTarget = Quaternion.LookRotation(rotateDir);
    towerVisual.rotation = Quaternion.Slerp(towerVisual.rotation, rotateTarget, 1f);
  }
}