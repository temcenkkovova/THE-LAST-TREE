using TMPro;
using UnityEngine;

public class BuildTowerUIPanel : MonoBehaviour
{
  public TMP_Text titleField;
  public TMP_Text damageField;


  public TMP_Text rangeField;
  public void Init(ShowedDataInfo dataInfo)
  {
    titleField.text = dataInfo.title;
    damageField.text = "35";
    rangeField.text = "7.5";
  }
}