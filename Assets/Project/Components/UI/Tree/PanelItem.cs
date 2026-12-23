using System;
using UnityEngine;
using UnityEngine.UI;

public class PanelItem : MonoBehaviour
{
  public bool isSelected = false;
  public GameObject selectedBorder;
  public event Action<PanelItem> OnClicked;
  public Image fillImage;

  private TreeEntity treeEntity;
  private TreeHealth treeHealth;
  public void Init(TreeEntity treeEntity)
  {
    this.treeEntity = treeEntity;
    treeHealth = treeEntity.GetComponent<TreeHealth>();
    treeHealth.OnHealthChanged += FillHealthBar;
    selectedBorder.SetActive(false);
    FillHealthBar(treeHealth.CurrentHealth);
  }

  public void SelectItem()
  {
    isSelected = true;
    selectedBorder.SetActive(true);
  }
  public void UnSelectItem()
  {
    isSelected = false;
    selectedBorder.SetActive(false);
  }

  public void HandleClickOnItem()
  {
    OnClicked?.Invoke(this);
  }
  public void FillHealthBar(int health)
  {
    if (treeHealth.MaxHealth <= 0) return;
    float percentage = (float)health / treeHealth.MaxHealth;
    float result = Mathf.Clamp01(percentage);
    fillImage.fillAmount = result;
  }
  void OnDestroy()
  {
    if (treeHealth != null)
      treeHealth.OnHealthChanged -= FillHealthBar;
  }

  public TreeEntity GetTreeItem()
  {
    return treeEntity;
  }
}