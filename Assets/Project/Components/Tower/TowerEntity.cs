using DG.Tweening;
using UnityEngine;

public class TowerEntity : MonoBehaviour, ISelectable
{

  public int AttackDamage { get; private set; } = 50;
  public float AttackSpeed { get; private set; } = 2;
  public float AttackRadius { get; private set; } = 5;
  public int Level { get; private set; }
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