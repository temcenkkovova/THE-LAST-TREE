using System;
using TMPro;
using UnityEngine;

public class AwakeTreeUIPanel : MonoBehaviour
{
  public TMP_Text titleField;
  public TMP_Text descriptionField;
  public event Action OnAwakeClicked;
  public void Init(ShowedDataInfo dataInfo)
  {
    titleField.text = dataInfo.title;

  }
  public void HandleAwakeBtnClick()
  {
    OnAwakeClicked?.Invoke();
  }
}