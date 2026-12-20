using TMPro;
using UnityEngine;

public class LifeEnergyUI : MonoBehaviour
{
  public TMP_Text energyField;
  public TMP_Text incomeEnergyField;


  void Start()
  {

    energyField.text = LifeEnergyController.currentEnergy.ToString();
    incomeEnergyField.text = $"{LifeEnergyController.CurrentEnergyIncome} /s";
  }
  void OnEnable()
  {
    LifeEnergyController.OnEnergyChanged += ShowLifeEnergy;
    LifeEnergyController.OnIncomeChanged += ShowIncomeEnergy;
  }
  public void ShowLifeEnergy(float energy)
  {
    energyField.text = energy.ToString("F0");
  }
  public void ShowIncomeEnergy(float incomeValue)
  {
    incomeEnergyField.text = $"{incomeValue.ToString()} /s";
  }
  void OnDisable()
  {

    LifeEnergyController.OnEnergyChanged -= ShowLifeEnergy;
    LifeEnergyController.OnIncomeChanged -= ShowIncomeEnergy;
  }
}