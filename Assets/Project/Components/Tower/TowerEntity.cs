using System;
using DG.Tweening;
using UnityEngine;

public class TowerEntity : MonoBehaviour, ISelectable
{
  public int Level { get; private set; } = 1;
  public event Action OnUpgrade;
  public Transform towerAttackRadiusAreaVisual;
  private TowerTargetSystem towerTargetSystem;
  public Tower TowerData { get; private set; }
  private TowerConfig towerConfig;

  private TowerAttack towerAttack;

  void Awake()
  {
    towerAttack = GetComponent<TowerAttack>();
    towerTargetSystem = GetComponent<TowerTargetSystem>();
  }
  public void Init(TowerConfig towerConfig)
  {
    TowerData = new Tower(towerConfig);
    this.towerConfig = towerConfig;
  }
  void Start()
  {
    if (towerAttack != null)
      towerAttack.InitAttackData(TowerData);

    if (towerTargetSystem != null)
    {
      towerTargetSystem.Init(TowerData);

    }


    float diameter = TowerData.AttackRadius * 2f;
    towerAttackRadiusAreaVisual.localScale = new Vector3(diameter, diameter, 1f);

  }

  public void UpgradeTower()
  {
    if (Level >= TowerData.MaxLevel) return;
    AudioManager.Instance.PlayUpgrade(0.2f);
    GameplayNotificationController.SetUpgradeNotification();
    TowerData.Upgrade();
    Level++;
    float diameter = TowerData.AttackRadius * 2f;
    towerAttackRadiusAreaVisual.localScale = new Vector3(diameter, diameter, 1f);
  }

}