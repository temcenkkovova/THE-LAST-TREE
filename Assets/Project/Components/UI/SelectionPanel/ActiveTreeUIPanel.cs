using System;
using TMPro;
using UnityEngine;

public class ActiveTreeUIPanel : MonoBehaviour
{
  public TMP_Text titleField;
  public TMP_Text treeEnergy; // health
  public TMP_Text guardiansField;
  public TMP_Text lifeIncomeField;
  public event Action OnHealBtnClicked;

  public void Init(ShowedDataInfo dataInfo)
  {
    titleField.text = dataInfo.title;
    treeEnergy.text = dataInfo.currentEnergy.ToString();
    guardiansField.text = "0 / 3";
    lifeIncomeField.text = "1.76/s";
  }

  public void HandleHealBtnClick()
  {
    OnHealBtnClicked?.Invoke();
  }
}