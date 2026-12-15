using DG.Tweening;
using UnityEngine;

public class TowerEntity : MonoBehaviour
{

  private int AttackDamage = 20;
  private float AttackSpeed = 2;
  private float AttackRadius = 5;
  public Transform towerAttackRadiusAreaVisual;


  private TowerAttack towerAttack;

  void Awake()
  {
    towerAttack = GetComponent<TowerAttack>();
  }

  void Start()
  {
    if (towerAttack != null)
      towerAttack.Init(AttackSpeed, AttackDamage, AttackRadius);

    towerAttackRadiusAreaVisual.DOScale(AttackRadius, 0.1f);

  }

}