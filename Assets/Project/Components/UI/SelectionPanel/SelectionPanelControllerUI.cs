using UnityEngine;

public class SelectionPanelControllerUI : MonoBehaviour
{
  public SelectionPanelController selectionPanelController;
  public PanelInfoUI panelInfo;
  public TreesManager treesManager;

  void Start()
  {
    if (selectionPanelController != null)
    {
      selectionPanelController.OnShowPanel += ShowUIPanel;
      selectionPanelController.OnHidePanel += HideUIPanel;
    }

  }

  public void ShowUIPanel(ShowedDataInfo dataInfo)
  {
    panelInfo.Init(dataInfo);
    AudioManager.Instance.PlayOpenPanel(0.5f);

  }
  public void HideUIPanel()
  {
    panelInfo.Hide();
  }

  void OnDisable()
  {
    if (selectionPanelController != null)
    {
      selectionPanelController.OnShowPanel -= ShowUIPanel;
      selectionPanelController.OnHidePanel -= HideUIPanel;
    }


  }

  public void HandleClosePanel() // UI btn calls it
  {
    selectionPanelController.Hide();

  }
  public void HandleAwakenBtnClick()
  {
    treesManager.AwakeTree();
  }
}