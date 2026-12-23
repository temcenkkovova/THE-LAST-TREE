using TMPro;
using UnityEngine;

public class PanelInfoUI : MonoBehaviour
{

  public ActiveTreeUIPanel activeTreeUIPanelPrefab;
  public AwakeTreeUIPanel awakeTreeUIPanelPrefab;
  public ActiveTowerUIPanel activeTowerUIPanelPrefab;
  public BuildTowerUIPanel buildTowerUIPanelPrefab;
  public TreesManager treesManager;
  public BuildSpotSelector buildSpotSelector;
  private AwakeTreeUIPanel currentAwakeTreePanel;
  private ActiveTreeUIPanel activeTreeUI;
  private ActiveTowerUIPanel activeTowerUIPanel;


  // На будущее сделать две отдельные панели одну для активного дерева другую для неактивного
  public void Init(ShowedDataInfo dataInfo)
  {
    if (currentAwakeTreePanel != null)
      currentAwakeTreePanel.OnAwakeClicked -= HandleClickAwakeBtn;
    if (activeTreeUI != null)
      activeTreeUI.OnHealBtnClicked -= HandleClickHealBtn;
    //ResetFields();
    foreach (Transform child in this.transform)
    {
      if (child.tag == "Panel")
      {
        Destroy(child.gameObject);
      }
    }
    gameObject.SetActive(true);

    if (dataInfo == null) return;

    ParentInfoType type = dataInfo.parentInfoType;
    switch (type)
    {
      case ParentInfoType.Tower:
        if (dataInfo.isActive)
        {
          ActiveTowerUIPanel activeTowerUI = Instantiate(activeTowerUIPanelPrefab, transform);
          activeTowerUI.Init(dataInfo);
          activeTowerUIPanel = activeTowerUI;
          activeTowerUIPanel.OnUpgradePressed += HandleUpgradeBtn;
        }
        else
        {
          BuildTowerUIPanel buildTowerUIPanel = Instantiate(buildTowerUIPanelPrefab, transform);
          buildTowerUIPanel.Init(dataInfo);
        }
        break;
      case ParentInfoType.Tree:
        if (dataInfo.isActive)
        {
          ActiveTreeUIPanel activeTreeUIPanel = Instantiate(activeTreeUIPanelPrefab, transform);
          activeTreeUIPanel.Init(dataInfo);
          activeTreeUI = activeTreeUIPanel;
          activeTreeUI.OnHealBtnClicked += HandleClickHealBtn;
        }
        else
        {
          AwakeTreeUIPanel awakeTreeUIPanel = Instantiate(awakeTreeUIPanelPrefab, transform);
          awakeTreeUIPanel.Init(dataInfo);
          currentAwakeTreePanel = awakeTreeUIPanel;
          currentAwakeTreePanel.OnAwakeClicked += HandleClickAwakeBtn;

        }
        break;

    }

  }
  void OnDisable()
  {
    if (currentAwakeTreePanel != null)
      currentAwakeTreePanel.OnAwakeClicked -= HandleClickAwakeBtn;

    if (activeTreeUI != null)
      activeTreeUI.OnHealBtnClicked -= HandleClickHealBtn;

    if (activeTowerUIPanel != null)
    {
      activeTowerUIPanel.OnUpgradePressed -= HandleClickHealBtn;
    }
  }
  public void HandleClickAwakeBtn()
  {
    treesManager.AwakeTree();
  }
  public void HandleClickHealBtn()
  {
    treesManager.RealizedTreeHeal();
  }
  public void HandleUpgradeBtn()
  {
    buildSpotSelector.HandleUpgradeTower();
    Debug.Log("s");
  }
  public void Hide()
  {
    gameObject.SetActive(false);
  }


}