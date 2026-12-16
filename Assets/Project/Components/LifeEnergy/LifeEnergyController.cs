using System;
using UnityEngine;

public class LifeEnergyController : MonoBehaviour
{

  static public float currentEnergy;

  public float CurrentEnergy => currentEnergy;

  static public event Action<float> OnEnergyChanged;

  static public event Action OnReachedZeroEnergy;

  void Start()
  {
    currentEnergy = 100f;
    OnEnergyChanged?.Invoke(currentEnergy);
  }

  static public bool IsEnoughEnergy(float amount)
  {
    if (currentEnergy > amount)
    {
      return true;
    }
    else
    {
      return false;
    }

  }
  static public void IncreaseEnergy(float energyAmount)
  {
    currentEnergy += energyAmount;

    if (currentEnergy > 100) currentEnergy = 100;

    OnEnergyChanged?.Invoke(currentEnergy);

  }
  static public void ReduceEnergy(float energyAmount)
  {
    currentEnergy -= energyAmount;
    if (currentEnergy <= 0)
    {
      OnReachedZeroEnergy?.Invoke();
      currentEnergy = 0;
      OnEnergyChanged?.Invoke(currentEnergy);
      return;
    }

    OnEnergyChanged?.Invoke(currentEnergy);
  }

}