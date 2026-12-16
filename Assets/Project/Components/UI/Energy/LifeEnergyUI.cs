using TMPro;
using UnityEngine;

public class LifeEnergyUI : MonoBehaviour
{
  public TMP_Text energyField;


  void Start()
  {

    energyField.text = LifeEnergyController.currentEnergy.ToString();
  }
  void OnEnable()
  {
    LifeEnergyController.OnEnergyChanged += ShowLifeEnergy;
  }
  public void ShowLifeEnergy(float energy)
  {
    energyField.text = energy.ToString("F0");
  }

  void OnDisable()
  {

    LifeEnergyController.OnEnergyChanged -= ShowLifeEnergy;
  }
}