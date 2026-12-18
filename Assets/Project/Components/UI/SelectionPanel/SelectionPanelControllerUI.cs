using UnityEngine;

public class SelectionPanelControllerUI : MonoBehaviour
{
  public SelectionPanelController selectionPanelController;
  public PanelInfoUI panelInfo;

  void Start()
  {
    if (selectionPanelController != null)
      selectionPanelController.OnShowPanel += ShowUIPanel;
  }

  public void ShowUIPanel(ShowedDataInfo dataInfo)
  {
    panelInfo.Init();
    if (dataInfo.isActive)
    {

    }
    else
    {

    }
  }

  void OnDisable()
  {
    if (selectionPanelController != null)
      selectionPanelController.OnShowPanel -= ShowUIPanel;
  }

  public void HandleClosePanel()
  {
    panelInfo.Hide();
  }
}