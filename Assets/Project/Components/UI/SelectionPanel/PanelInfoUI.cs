using TMPro;
using UnityEngine;

public class PanelInfoUI : MonoBehaviour
{
  public TMP_Text titleField;
  public TMP_Text levelField;
  public TMP_Text treeEnergy; // health
  public TMP_Text costAwakeField;
  public TMP_Text awakenDescription;

  public GameObject awakeBtn;

  // На будущее сделать две отдельные панели одну для активного дерева другую для неактивного
  public void Init(ShowedDataInfo dataInfo)
  {
    ResetFields();
    gameObject.SetActive(true);

    if (!dataInfo.isActive)
    {

      awakeBtn.SetActive(true);
      titleField.text = "Dormant Tree";
      awakenDescription.text = "Restore this tree to grow a green zone";
      costAwakeField.text = dataInfo.awakenCost.ToString();
    }
    else
    {
      titleField.text = dataInfo.title;
      levelField.text = dataInfo.level.ToString();
      treeEnergy.text = dataInfo.currentEnergy.ToString();
      awakeBtn.SetActive(false);
    }
  }


  private void ResetFields()
  {
    titleField.text = "";
    levelField.text = "";
    treeEnergy.text = "";
    costAwakeField.text = "";
    awakenDescription.text = "";
  }
  public void Hide()
  {
    gameObject.SetActive(false);
  }


}