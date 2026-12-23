using System;
using UnityEngine;

public class BuildController : MonoBehaviour
{
  // checks build condition
  public TowerEntity towerPrefab;
  public float towerCost = 50f;
  public event Action OnBuildTower;

  public void TryBuild(TowerBuildSpot spot)
  {
    if (!spot.CheckOccupiedStatus() && LifeEnergyController.IsEnoughEnergy(towerCost))
    {
      LifeEnergyController.ReduceEnergy(towerCost);
      TowerEntity tower = Instantiate(towerPrefab, spot.GetBuildPosition(), Quaternion.identity); // for future I can save spot in towerComponent if i want to sell tower
      AudioManager.Instance.PlayBuild(0.2f);
      OnBuildTower?.Invoke();
      spot.HideSpot();

    }
  }
}