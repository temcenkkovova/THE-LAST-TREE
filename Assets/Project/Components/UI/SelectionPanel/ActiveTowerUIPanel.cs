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

  public void Init(ShowedDataInfo dataInfo)
  {
    titleField.text = dataInfo.title;
    damageField.text = dataInfo.damage.ToString();
    levelField.text = dataInfo.level.ToString();
    intervalField.text = "1.2s";
    rangeField.text = "3";
  }

}