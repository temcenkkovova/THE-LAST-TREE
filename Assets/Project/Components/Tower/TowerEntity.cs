using UnityEngine;

public class TowerEntity : MonoBehaviour
{

  private int AttackDamage;
  private float AttackSpeed;
  private float AttackRadius;

  private TowerAttack towerAttack;

  void Awake()
  {
    towerAttack = GetComponent<TowerAttack>();
  }

  void Start()
  {
    if (towerAttack != null)
      towerAttack.Init(AttackSpeed, AttackDamage, AttackRadius);
  }

}