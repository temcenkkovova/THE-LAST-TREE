using System;
using UnityEngine;

public class QuestController : MonoBehaviour
{
  public int requiredAmount { get; private set; } = 9;
  private int currentAmount = 1;

  public TreesManager treesManager;

  void OnEnable()
  {
    if (treesManager != null)
    {
      treesManager.OnTreeAwake += IncreaseCurrentAmount;
      treesManager.OnDeadTree += DecreaseCurrentAmount;
    }


  }

  void OnDisable()
  {
    if (treesManager != null)
    {
      treesManager.OnTreeAwake -= IncreaseCurrentAmount;
      treesManager.OnDeadTree -= DecreaseCurrentAmount;
    }

  }

  public event Action<int> OnCurrentAmountChanged;

  public void IncreaseCurrentAmount()
  {
    currentAmount++;
    OnCurrentAmountChanged?.Invoke(currentAmount);
  }
  public void DecreaseCurrentAmount()
  {
    if (currentAmount <= 0) return;
    currentAmount--;

    OnCurrentAmountChanged?.Invoke(currentAmount);
  }
}
