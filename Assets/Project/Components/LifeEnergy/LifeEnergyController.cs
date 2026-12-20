using System;
using System.Collections;
using UnityEngine;

public class LifeEnergyController : MonoBehaviour
{

  static public float currentEnergy;

  public float CurrentEnergy => currentEnergy;

  static public event Action<float> OnEnergyChanged;

  static public event Action OnReachedZeroEnergy;
  static public float CurrentEnergyIncome { get; private set; } = 2.5f;
  static public event Action<float> OnIncomeChanged;
  private int incomeInterval = 1;



  static public void AddEnergyIncome(float incomeAmount)
  {
    CurrentEnergyIncome += incomeAmount;
    OnIncomeChanged?.Invoke(CurrentEnergyIncome);
  }
  static public void ReduceEnergyIncome(float incomeAmount)
  {
    CurrentEnergyIncome -= incomeAmount;
    if (CurrentEnergyIncome < 0) CurrentEnergyIncome = 0;
    OnIncomeChanged?.Invoke(CurrentEnergyIncome);
  }

  void Start()
  {
    currentEnergy = 100f;
    OnEnergyChanged?.Invoke(currentEnergy);
    StartCoroutine(energyIncomeCoroutine());
  }

  IEnumerator energyIncomeCoroutine()
  {
    while (true)
    {
      yield return new WaitForSeconds(incomeInterval);
      IncreaseEnergy(CurrentEnergyIncome);

    }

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