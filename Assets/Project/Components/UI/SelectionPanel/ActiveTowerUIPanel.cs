using System;
using TMPro;
using UnityEngine;

public class ActiveTowerUIPanel : MonoBehaviour
{
  public TMP_Text titleField;
  public TMP_Text damageField;
  public TMP_Text levelField;
  public TMP_Text intervalField;
  public TMP_Text rangeField;
  public TMP_Text upgradeCost;
  public event Action OnUpgradePressed;
  public void Init(ShowedDataInfo dataInfo)
  {
    titleField.text = dataInfo.title;
    damageField.text = dataInfo.damage.ToString();
    levelField.text = dataInfo.level.ToString();
    intervalField.text = dataInfo.intervalAttack.ToString();
    rangeField.text = dataInfo.rangeAttack.ToString();
    upgradeCost.text = dataInfo.upgradeCost.ToString("F0");
  }
  public void HandleUpgradeClick()
  {
    OnUpgradePressed?.Invoke();
  }
}