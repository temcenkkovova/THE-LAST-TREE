using TMPro;
using UnityEngine;

public class QuestUI : MonoBehaviour
{
  public QuestController questController;
  public TMP_Text questField;

  void Start()
  {
    questField.text = $"1 / {questController.requiredAmount}";
  }

  void OnEnable()
  {
    if (questController == null) return;
    questController.OnCurrentAmountChanged += ShowQuestInfo;
  }

  void OnDisable()
  {
    if (questController == null) return;
    questController.OnCurrentAmountChanged -= ShowQuestInfo;
  }

  public void ShowQuestInfo(int amount)
  {
    questField.text = $"{amount} / {questController.requiredAmount}";
  }
}