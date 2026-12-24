using System;
using UnityEngine;

public class BuildController : MonoBehaviour
{


  public TowerConfig towerConfig; // В будущем когда будет два и большем типов башен надо будет получать конфиг башни от UI кнопки . То есть на кнопке компонента которая содержит конфиг башню по которой я нажал что бы построить

  public event Action OnBuildTower;

  public void TryBuild(TowerBuildSpot spot)
  {
    if (towerConfig == null) return;
    if (!spot.CheckOccupiedStatus() && LifeEnergyController.IsEnoughEnergy(towerConfig.Cost))
    {
      LifeEnergyController.ReduceEnergy(towerConfig.Cost);
      TowerEntity tower = Instantiate(towerConfig.towerPrefab, spot.GetBuildPosition(), Quaternion.identity); // for future I can save spot in towerComponent if i want to sell tower
      tower.Init(towerConfig);
      AudioManager.Instance.PlayBuild(0.2f);
      OnBuildTower?.Invoke();
      spot.HideSpot();

    }
  }
}