using DG.Tweening;
using UnityEngine;

public class TowerEntity : MonoBehaviour, ISelectable
{

  public int AttackDamage { get; private set; } = 50;
  public float AttackSpeed { get; private set; } = 2;
  public float AttackRadius { get; private set; } = 3.5f;
  public int Level { get; private set; }
  public Transform towerAttackRadiusAreaVisual;
  private TowerTargetSystem towerTargetSystem;


  private TowerAttack towerAttack;

  void Awake()
  {
    towerAttack = GetComponent<TowerAttack>();
    towerTargetSystem = GetComponent<TowerTargetSystem>();
  }

  void Start()
  {
    if (towerAttack != null)
      towerAttack.Init(AttackSpeed, AttackDamage, AttackRadius);

    if (towerTargetSystem != null)
    {
      towerTargetSystem.Init(AttackRadius);

    }


    float diameter = AttackRadius * 2f;
    towerAttackRadiusAreaVisual.localScale = new Vector3(diameter, diameter, 1f);

  }

}